namespace DustInTheWind.ConsoleTools.Commando;

/// <summary>
/// What the application does with the arguments that no parameter of the command uses, like a misspelled option or
/// an operand too many.
/// </summary>
public enum UnknownArgumentHandling
{
	/// <summary>
	/// Each one is written as a warning, and the command runs. This is the default.
	/// </summary>
	Warn = 0,

	/// <summary>
	/// They are a usage error, an <see cref="UnknownArgumentException"/>: the command does not run.
	/// </summary>
	Error,

	/// <summary>
	/// They are ignored, and the command runs.
	/// </summary>
	Ignore
}