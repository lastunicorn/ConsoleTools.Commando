namespace DustInTheWind.ConsoleTools.Commando;

/// <summary>
/// Exception thrown when an option that needs a value is given without one, like <c>--value</c> at the end of the
/// command line, or right before <c>--</c>.
/// </summary>
public class OptionValueMissingException(string commandName, string optionName)
	: CommandUsageException(commandName, BuildMessage(optionName))
{
	/// <summary>
	/// The name of the option, written the way the syntax writes it, like <c>--value</c>.
	/// </summary>
	public string OptionName { get; } = optionName;

	private static string BuildMessage(string optionName)
	{
		return $"Option '{optionName}' needs a value.";
	}
}