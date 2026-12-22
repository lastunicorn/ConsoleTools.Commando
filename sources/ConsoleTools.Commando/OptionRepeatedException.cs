namespace DustInTheWind.ConsoleTools.Commando;

/// <summary>
/// Exception thrown when an option that takes a single value is given more than once, with different values.
/// A list option can be repeated: its values are added together.
/// </summary>
public class OptionRepeatedException(string commandName, string optionName)
	: CommandUsageException(commandName, BuildMessage(optionName))
{
	/// <summary>
	/// The name of the option, written the way the syntax writes it, like <c>--value</c>.
	/// </summary>
	public string OptionName { get; } = optionName;

	private static string BuildMessage(string optionName)
	{
		return $"Option '{optionName}' is given more than once.";
	}
}