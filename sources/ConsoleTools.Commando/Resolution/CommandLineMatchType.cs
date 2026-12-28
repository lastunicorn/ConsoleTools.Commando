namespace DustInTheWind.ConsoleTools.Commando.Resolution;

/// <summary>
/// What the resolution of a command line finds, from the <see cref="CommandMatchType"/> of its candidate commands.
/// </summary>
internal enum CommandLineMatchType
{
	/// <summary>
	/// No command is a candidate: the command line names no command, and no anonymous command can take it.
	/// </summary>
	NoMatch = 0,

	/// <summary>
	/// A single candidate matches better than all the others, and some of its optional parameters get no value. It
	/// runs.
	/// </summary>
	Partial,

	/// <summary>
	/// A single candidate matches better than all the others, and each of its parameters gets a value. It runs.
	/// </summary>
	Full,

	/// <summary>
	/// Several candidates can run, and none of them matches better than all the others, like two that use the same
	/// arguments and get a value for each of their parameters, or two that each use an argument that the other does
	/// not.
	/// </summary>
	Multiple,

	/// <summary>
	/// The help command runs instead: the command line is empty, or it asks for the help through the help option.
	/// </summary>
	Help,

	/// <summary>
	/// No candidate matches, and the first one gets no value for a mandatory parameter.
	/// </summary>
	OnlyName,

	/// <summary>
	/// No candidate matches, and the tokens cannot be bound to the parameters of the first one, like an option given
	/// without the value it needs.
	/// </summary>
	InvalidArguments
}