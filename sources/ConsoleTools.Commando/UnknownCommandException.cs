namespace DustInTheWind.ConsoleTools.Commando;

/// <summary>
/// Exception thrown when no command matches the command line: no command has the name written on it, or, when
/// it has no command name, there is no anonymous command.
/// </summary>
public class UnknownCommandException(string commandName = null)
	: CommandUsageException(commandName, Resources.ErrorMessage_UnknownCommand);