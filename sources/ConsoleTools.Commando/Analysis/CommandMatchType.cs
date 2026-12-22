namespace DustInTheWind.ConsoleTools.Commando.Analysis;

internal enum CommandMatchType
{
	/// <summary>
	/// The command does not match the request.
	/// </summary>
	NoMatch = 0,

	/// <summary>
	/// The command has optional parameters that are not matched by the provided arguments, or
	/// there are arguments from the request that remain unused.
	/// </summary>
	Partial,

	/// <summary>
	/// The command has all the parameters matched by the provided arguments, and
	/// no arguments from the request remain unused.
	/// </summary>
	Full,

	/// <summary>
	/// The command line asks for the help of the command, through the help option.
	/// </summary>
	HelpRequested
}