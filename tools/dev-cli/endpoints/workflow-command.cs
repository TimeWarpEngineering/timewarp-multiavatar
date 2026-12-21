#region Purpose
// CI workflow command: pull requests build and test; release promotes the CI artifact.
#endregion
#region Design
// Release mode never restores, builds, or packs the product. It promotes the
// Packages-* artifact the green master push already built (tag-gate,
// check-version, locate-run, download-artifact, verify, push). Verify checks
// the nupkg names against the props version and the ganda attestation of
// HEAD's tree. This repo ships one nupkg and no symbol package. The push
// copies that nupkg into its own directory before dotnet nuget push, so a
// stray sibling cannot ride along.
// workflow_dispatch maps to merge unless --mode release is passed. workflow.yml
// passes that only behind confirm=release. mode=probe never calls this command.
// The pull-request path is the shared PullRequestBuildClassifier, then
// self-install, clean, build, and test. Repo additions to the classifier live
// in .tools/timewarp/dev-cli/dev.jsonc under pullRequestBuild.
#endregion

namespace DevCli.Commands;

[NuruRoute("workflow", Description = "Execute full CI workflow")]
public sealed partial class WorkflowCommand : ICommand<Unit>
{
  [Option("mode", "m", Description = "CI mode: pr, merge, or release (auto-detected from GITHUB_EVENT_NAME if not specified)")]
  public string? Mode { get; set; }

  [Option("api-key", Description = "NuGet API key for publishing (from OIDC Trusted Publishing)")]
  public string? ApiKey { get; set; }

  internal sealed partial class Handler : IRequestHandler<WorkflowCommand, Unit>
  {
    private const string ArtifactsSubPath = "artifacts/packages";
    private const string NuGetSource = "https://api.nuget.org/v3/index.json";

    private readonly ITerminal Terminal;
    private readonly NuGetVersionService NuGetVersionService;
    private readonly IRepoConfigService RepoConfigService;
    private readonly IPackableProjectService PackableProjectService;
    private CancellationToken CancellationToken;
    private string RepoRoot = null!;
    private string DevBin = null!;

    public Handler
    (
      ITerminal terminal,
      NuGetVersionService nuGetVersionService,
      IRepoConfigService repoConfigService,
      IPackableProjectService packableProjectService
    )
    {
      Terminal = terminal;
      NuGetVersionService = nuGetVersionService;
      RepoConfigService = repoConfigService;
      PackableProjectService = packableProjectService;
    }

    public async ValueTask<Unit> Handle(WorkflowCommand command, CancellationToken cancellationToken)
    {
      ArgumentNullException.ThrowIfNull(command);
      CancellationToken = cancellationToken;

      string? eventName = Environment.GetEnvironmentVariable("GITHUB_EVENT_NAME");
      CiMode ciMode = CiModeDetector.DetermineMode(command.Mode, eventName);

      if (string.IsNullOrEmpty(command.Mode))
      {
        string displayEventName = eventName ?? "(not set)";
        Terminal.WriteLine($"Detected GITHUB_EVENT_NAME: {displayEventName} -> Mode: {ciMode}");
      }

      if (!FindRepoRoot()) return Unit.Value;

      if (ciMode == CiMode.Release)
      {
        await RunReleaseWorkflowAsync(command.ApiKey);
        return Unit.Value;
      }

      PullRequestBuildDecision pullRequestBuildDecision = await PullRequestBuildClassifier.DecideAsync(RepoRoot, CancellationToken);
      Terminal.WriteLine(pullRequestBuildDecision.Message);
      if (!pullRequestBuildDecision.RequiresBuild)
      {
        Terminal.WriteLine("\nWorkflow completed successfully!".Green());
        return Unit.Value;
      }

      Terminal.WriteLine("Pipeline: self-install -> clean -> build -> test");
      if (!await SelfInstallAsync()) return Unit.Value;
      if (!await RunStepAsync("clean", "Clean failed!")) return Unit.Value;
      if (!await RunStepAsync("build", "Build failed!")) return Unit.Value;
      if (!await RunStepAsync("test", "Tests failed!")) return Unit.Value;

      Terminal.WriteLine("\nWorkflow completed successfully!".Green());
      return Unit.Value;
    }

    private bool FindRepoRoot()
    {
      string? root = Git.FindRoot();
      if (root is null)
      {
        Terminal.WriteErrorLine("Error: could not find repository root.");
        Environment.ExitCode = 1;
        return false;
      }

      RepoRoot = root;
      string binaryName = OperatingSystem.IsWindows() ? "dev.exe" : "dev";
      DevBin = Path.Combine(RepoRoot, "bin", binaryName);
      return true;
    }

    private async Task<bool> SelfInstallAsync()
    {
      int exitCode = await DotNet.Run()
        .WithFile("tools/dev-cli/dev.cs")
        .WithArguments("self-install")
        .WithWorkingDirectory(RepoRoot)
        .WithNoValidation()
        .RunAsync(CancellationToken);

      if (exitCode != 0)
      {
        Terminal.WriteErrorLine("Self-install failed!".Red());
        Environment.ExitCode = exitCode;
        return false;
      }

      return true;
    }

    private async Task<bool> RunStepAsync(string subcommand, string failureMessage)
    {
      int exitCode = await Shell.Builder(DevBin)
        .WithArguments(subcommand)
        .WithNoValidation()
        .RunAsync(CancellationToken);

      if (exitCode != 0)
      {
        Terminal.WriteErrorLine(failureMessage.Red());
        Environment.ExitCode = exitCode;
        return false;
      }

      return true;
    }

    private static string ShortSha(string? sha) =>
      string.IsNullOrEmpty(sha) ? "(unknown)" : sha.Length > 7 ? sha[..7] : sha;

    private void WriteStepBanner(string title)
    {
      Terminal.WriteLine("");
      Terminal.WriteLine("===============================================================================");
      Terminal.WriteLine($"  {title}");
      Terminal.WriteLine("===============================================================================");
    }

    private void AbortPipeline(string reason)
    {
      Terminal.WriteLine("");
      Terminal.WriteLine("===============================================================================");
      Terminal.WriteLine($"  Pipeline ABORTED — {reason}");
      Terminal.WriteLine("===============================================================================");
      Environment.ExitCode = 1;
    }
  }
}
