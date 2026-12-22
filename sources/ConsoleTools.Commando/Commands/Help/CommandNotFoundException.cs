namespace DustInTheWind.ConsoleTools.Commando.Commands.Help;

/// <summary>
/// Exception thrown by the help command when it is asked about a command that does not exist.
/// </summary>
public class CommandNotFoundException(string commandName)
	: CommandUsageException(commandName, BuildMessage(commandName))
{
	private static string BuildMessage(string commandName)
	{
		return string.Format(Resources.ErrorMessage_CommandNotFound, commandName);
	}
}