namespace DustInTheWind.ConsoleTools.Commando;

/// <summary>
/// The data of the <see cref="Application.UsageError"/> event, raised when a run fails because of a mistake on the
/// command line.
/// </summary>
public class UsageErrorEventArgs(CommandUsageException exception) : EventArgs
{
	/// <summary>
	/// The exception that describes the mistake.
	/// </summary>
	public CommandUsageException Exception { get; } = exception;

	/// <summary>
	/// Set it to <c>true</c> when the handler reported the error itself, so that the application does not write
	/// its own report to the console.
	/// </summary>
	public bool IsHandled { get; set; }

	/// <summary>
	/// The exit code of the failed run, 2 by default, the usual code for a usage error. The handler can change it.
	/// The application writes it to <see cref="Environment.ExitCode"/> after the handler returns, and returns it
	/// from <see cref="Application.RunAsync"/>.
	/// </summary>
	public int ExitCode { get; set; } = 2;
}