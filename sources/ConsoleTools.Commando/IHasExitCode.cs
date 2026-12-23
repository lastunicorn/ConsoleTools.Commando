namespace DustInTheWind.ConsoleTools.Commando;

/// <summary>
/// Implemented by a view model whose outcome decides the exit code of a successful run, like a search that found
/// nothing. A command that implements <see cref="IConsoleCommand"/> is its own view model, so it can implement it
/// too. The code is read after the views have displayed the view model, and it replaces the one that the command may
/// have set in <see cref="Environment.ExitCode"/>.
/// </summary>
public interface IHasExitCode
{
	/// <summary>
	/// The exit code of the run.
	/// </summary>
	int ExitCode { get; }
}