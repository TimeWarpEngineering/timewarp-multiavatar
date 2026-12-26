#region Purpose
// Report a missing repository consistently from build and workflow.
#endregion

namespace DevCli.Commands;

internal static class RepositoryRoot
{
  public static string? Find(ITerminal terminal)
  {
    string? root = Git.FindRoot();
    if (root is null)
    {
      terminal.WriteErrorLine("Error: could not find repository root.");
      Environment.ExitCode = 1;
    }

    return root;
  }
}
