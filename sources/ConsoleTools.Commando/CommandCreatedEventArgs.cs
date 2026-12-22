namespace DustInTheWind.ConsoleTools.Commando;

/// <summary>
/// The data of the <see cref="Routing.CommandRouter.CommandCreated"/> event, raised when the command is created and
/// its parameters are set, before it is executed.
/// </summary>
public class CommandCreatedEventArgs : EventArgs
{
	/// <summary>
	/// The full name of the type of the command.
	/// </summary>
	public string CommandFullName { get; init; }

	/// <summary>
	/// The arguments of the command line.
	/// </summary>
	public string[] Args { get; init; }

	/// <summary>
	/// The arguments that no parameter of the command uses, as typed, in the order of the command line: the unknown
	/// options, the words taken as their values, and the operands left over. A short option from a group like
	/// <c>-abc</c> is written alone, like <c>-c</c>.
	/// </summary>
	public IReadOnlyList<string> UnusedArguments { get; init; }
}