namespace DustInTheWind.ConsoleTools.Commando;

/// <summary>
/// The data of the <see cref="Application.UnhandledApplicationException"/> event, raised when a run fails.
/// </summary>
public class UnhandledApplicationExceptionEventArgs(Exception exception) : EventArgs
{
	/// <summary>
	/// The exception that ended the run.
	/// </summary>
	public Exception Exception { get; } = exception;

	/// <summary>
	/// Set it to <c>true</c> when the handler reported the exception itself, so that the application does not
	/// write it to the console.
	/// </summary>
	public bool IsHandled { get; set; }

	/// <summary>
	/// The exit code of the failed run, 1 by default. The handler can change it. The application writes it to
	/// <see cref="Environment.ExitCode"/> after the handler returns, and returns it from
	/// <see cref="Application.RunAsync"/>.
	/// </summary>
	public int ExitCode { get; set; } = 1;
}