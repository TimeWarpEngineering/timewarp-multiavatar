#region Purpose
// Build all projects in the repository
#endregion
#region Design
// Discovers the repository root dynamically using Git.FindRoot()
// Streams MSBuild output via Amuru RunAsync by default; --quiet uses CaptureAsync
#endregion

namespace DevCli.Commands;

[NuruRoute("build", Description = "Build all projects in the repository")]
public sealed class BuildCommand : ICommand<Unit>
{
  [Option("quiet", "q", Description = "Hide build output unless the command fails")]
  public bool Quiet { get; set; }

  public sealed class Handler : IRequestHandler<BuildCommand, Unit>
  {
    private readonly ITerminal Terminal;

    public Handler(ITerminal terminal)
    {
      Terminal = terminal;
    }

    public async ValueTask<Unit> Handle(BuildCommand command, CancellationToken cancellationToken)
    {
      ArgumentNullException.ThrowIfNull(command);
      if (RepositoryRoot.Find(Terminal) is not string root) return Unit.Value;

      Terminal.WriteLine($"Building repository at {root}...");
      CommandResult commandResult = DotNet.Build()
        .WithConfiguration("Release")
        .WithWorkingDirectory(root)
        .WithNoValidation()
        .Build();

      int exitCode;
      if (command.Quiet)
      {
        CommandOutput commandOutput = await commandResult.CaptureAsync(cancellationToken);
        exitCode = commandOutput.ExitCode;
        if (exitCode != 0) Terminal.WriteErrorLine(commandOutput.Combined);
      }
      else
      {
        exitCode = await commandResult.RunAsync(cancellationToken);
      }

      if (exitCode != 0)
      {
        Terminal.WriteErrorLine("Build failed!".Red());
        Environment.ExitCode = exitCode;
        return Unit.Value;
      }

      Terminal.WriteLine("\nBuild completed successfully!".Green());
      return Unit.Value;
    }
  }
}
