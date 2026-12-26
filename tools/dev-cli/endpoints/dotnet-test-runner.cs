#region Purpose
// Run the Jaribu test project through Microsoft.Testing.Platform and collect CI coverage.
#endregion
#region Design
// Let dotnet test build so standalone dev test works on a clean checkout.
// Jaribu's Microsoft.Testing.Platform host rejects --filter. Use its named selectors.
// The tests compile as one project, so individual source files cannot run as runfiles.
// Keep artifacts/coverage in sync with the coverage upload in .github/workflows/workflow.yml.
#endregion

namespace DevCli;

internal static partial class DevTestRunners
{
  static partial void ConfigureRunner(TestCommand testCommand, ref IDevTestRunner? devTestRunner) =>
    devTestRunner = new DotNetTestRunner();
}

internal sealed class DotNetTestRunner : IDevTestRunner
{
  public string Name => "dotnet test";
  public DevTestOptions SupportedDevTestOptions =>
    DevTestOptions.FilterClass | DevTestOptions.FilterMethod | DevTestOptions.FilterTag | DevTestOptions.ExcludeTag;

  public async ValueTask<int> RunSuiteAsync(DevTestContext devTestContext, CancellationToken cancellationToken)
  {
    DotNetTestBuilder dotNetTestBuilder = DotNet.Test()
      .WithConfiguration("Release")
      .WithResultsDirectory("artifacts/coverage")
      .WithArguments("--coverage", "--coverage-output-format", "cobertura", "--coverage-output", "coverage.cobertura.xml")
      .WithWorkingDirectory(devTestContext.RepoRoot)
      .WithNoValidation();

    DevTestSelection devTestSelection = devTestContext.DevTestSelection;
    if (devTestSelection.FilterClass is string filterClass) dotNetTestBuilder.WithArguments("--filter-class", filterClass);
    if (devTestSelection.FilterMethod is string filterMethod) dotNetTestBuilder.WithArguments("--filter-method", filterMethod);
    foreach (string tag in devTestSelection.FilterTags) dotNetTestBuilder.WithArguments("--filter-tag", tag);
    foreach (string tag in devTestSelection.ExcludeTags) dotNetTestBuilder.WithArguments("--exclude-tag", tag);

    return await dotNetTestBuilder.RunAsync(cancellationToken);
  }

  public ValueTask<int> RunFileAsync(string filePath, DevTestContext devTestContext, CancellationToken cancellationToken)
  {
    Terminal.WriteErrorLine($"Cannot run {filePath} individually. Use dev test --filter-class to select tests in the project.");
    return ValueTask.FromResult(1);
  }
}
