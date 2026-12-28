namespace DustInTheWind.ConsoleTools.Commando.Resolution;

/// <summary>
/// How a candidate command matches the command line. Only its parameters count: the unknown arguments change nothing
/// here. They rank the candidates that can run before it does (<see cref="CommandMatch.IsBetterThan"/>), and are
/// handled once the command is chosen.
/// </summary>
internal enum CommandMatchType
{
	/// <summary>
	/// The command does not match the command line: a mandatory parameter gets no value, or the tokens cannot be bound
	/// to the parameters, like an option given without the value it needs.
	/// </summary>
	NoMatch = 0,

	/// <summary>
	/// Every mandatory parameter gets a value, but some optional parameters get none.
	/// </summary>
	Partial,

	/// <summary>
	/// Every parameter of the command gets a value.
	/// </summary>
	Full,

	/// <summary>
	/// The command line asks for the help of the command, through the help option.
	/// </summary>
	HelpRequested
}