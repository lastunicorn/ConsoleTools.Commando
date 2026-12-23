namespace DustInTheWind.ConsoleTools.Commando;

/// <summary>
/// Exception thrown when the command line has arguments that no parameter of the command uses, and the application
/// handles them as an error (<see cref="UnknownArgumentHandling.Error"/>). The command does not run.
/// </summary>
public class UnknownArgumentException(string commandName, IReadOnlyList<string> arguments, string suggestion = null)
	: CommandUsageException(commandName, BuildMessage(arguments, suggestion))
{
	/// <summary>
	/// The arguments that no parameter uses, as typed, in the order of the command line.
	/// </summary>
	public IReadOnlyList<string> Arguments { get; } = arguments ?? [];

	/// <summary>
	/// The option that the user probably meant, written as the user types it, like <c>--value</c> for
	/// <c>--vlaue</c>, or <c>null</c> when there is none.
	/// </summary>
	public string Suggestion { get; } = suggestion;

	private static string BuildMessage(IReadOnlyList<string> arguments, string suggestion)
	{
		IReadOnlyList<string> actualArguments = arguments ?? [];

		string message = actualArguments.Count == 1
			? $"Unknown argument: {actualArguments[0]}."
			: $"Unknown arguments: {string.Join(", ", actualArguments)}.";

		return suggestion == null
			? message
			: $"{message} Did you mean {suggestion}?";
	}
}