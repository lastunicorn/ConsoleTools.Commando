using DustInTheWind.ConsoleTools.Commando.Metadata;

namespace DustInTheWind.ConsoleTools.Commando.Resolution;

/// <summary>
/// The result of resolving a command line: the command that runs, and the values that the command line gives to its
/// parameters, still as text. Nothing is created or converted yet.
/// </summary>
public class CommandBinding
{
	/// <summary>
	/// Gets the command that runs. It is the help command when the command line asks for the help.
	/// </summary>
	public CommandMetadata Command { get; }

	/// <summary>
	/// Gets the name of the command, as typed on the command line, or <c>null</c> when the command line has none, as
	/// for an anonymous command. When the help option sends the run to the help command, it is the name of the help
	/// command.
	/// </summary>
	public string CommandName { get; }

	/// <summary>
	/// Gets the values given to the parameters of the command, as typed, in the order they were given. A list gets
	/// the values of all its occurrences, any other parameter a single value. A flag given without a value has a
	/// <c>null</c> value. A parameter that the command line does not give is left out.
	/// </summary>
	public IReadOnlyDictionary<ParameterMetadata, IReadOnlyList<string>> Values { get; }

	/// <summary>
	/// Gets the arguments that no parameter of the command uses, as typed, in the order of the command line: the
	/// unknown options, the words taken as their values, and the operands left over. A short option from a group like
	/// <c>-abc</c> is written alone, like <c>-c</c>.
	/// </summary>
	public IReadOnlyList<string> UnknownArguments { get; }

	/// <summary>
	/// Gets the option that the user probably meant when typing an unknown one, written as the user types it, like
	/// <c>--value</c> for <c>--vlaue</c>, or <c>null</c> when no option of the command has a name close enough. It
	/// is the suggestion for the first unknown option that has one.
	/// </summary>
	public string Suggestion { get; }

	internal CommandBinding(CommandMetadata command, string commandName, IReadOnlyDictionary<ParameterMetadata, IReadOnlyList<string>> values, IReadOnlyList<string> unknownArguments, string suggestion)
	{
		Command = command ?? throw new ArgumentNullException(nameof(command));
		CommandName = commandName;
		Values = values ?? throw new ArgumentNullException(nameof(values));
		UnknownArguments = unknownArguments ?? throw new ArgumentNullException(nameof(unknownArguments));
		Suggestion = suggestion;
	}
}