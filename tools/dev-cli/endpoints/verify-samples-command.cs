#region Purpose
// Report that the repository has no samples
#endregion
#region Design
// Keep the route until a released ganda audit supports opting out (task 036).
#endregion

namespace DevCli.Commands;

[NuruRoute("verify-samples", Description = "Report sample availability")]
public sealed class VerifySamplesCommand : ICommand<Unit>
{
  public sealed class Handler : IRequestHandler<VerifySamplesCommand, Unit>
  {
    private readonly ITerminal Terminal;

    public Handler(ITerminal terminal)
    {
      Terminal = terminal;
    }

    public ValueTask<Unit> Handle(VerifySamplesCommand command, CancellationToken cancellationToken)
    {
      Terminal.WriteLine("No samples in this repository");
      return ValueTask.FromResult(Unit.Value);
    }
  }
}
