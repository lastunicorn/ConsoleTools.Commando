namespace DustInTheWind.ConsoleTools.Commando.Analysis;

internal enum RequestMatchType
{
	/// <summary>
	/// No command is matching the request.
	/// </summary>
	NoMatch = 0,

	/// <summary>
	/// The command has optional parameters that are not matched by the provided arguments OR
	/// there are arguments from the request that remain unused.
	/// </summary>
	Partial,

	/// <summary>
	/// The command has all the parameters matched by the provided arguments and no arguments from th request remain unused.
	/// </summary>
	Full,

	/// <summary>
	/// Multiple commands fully match the request or, if there is no full match, multiple commands partially match the request.
	/// </summary>
	Multiple,

	/// <summary>
	/// The help command runs instead: the command line is empty, or it asks for the help through the help option.
	/// </summary>
	Help,

	/// <summary>
	/// The command name matches but not the parameters.
	/// </summary>
	OnlyName,

	/// <summary>
	/// The command name matches, but the arguments cannot be bound to the parameters, like an option given without
	/// the value it needs.
	/// </summary>
	InvalidArguments
}