namespace DustInTheWind.ConsoleTools.Commando.Output;

/// <summary>
/// The two streams to which Commando writes: the output of the commands, and the errors and the warnings. The
/// <see cref="SystemConsoleOutput"/>, the default, writes them to the console of the process. A
/// <see cref="TextWriterConsoleOutput"/> captures them, as in the tests of an application.
/// </summary>
public interface IConsoleOutput
{
	/// <summary>
	/// The standard output, for the output of the commands.
	/// </summary>
	IConsoleWriter Out { get; }

	/// <summary>
	/// The standard error, for the errors and the warnings, so that they are seen even when the output is redirected,
	/// and never read as data by the next program of a pipe.
	/// </summary>
	IConsoleWriter Error { get; }
}