namespace DustInTheWind.ConsoleTools.Commando;

/// <summary>
/// The base class of the exceptions caused by a mistake on the command line, like an unknown command or a
/// missing parameter, as opposed to a bug. <see cref="Application"/> reports them as usage errors: through the
/// <see cref="Application.UsageError"/> event, not <see cref="Application.UnhandledApplicationException"/>,
/// with no stack trace and with exit code 2.
/// </summary>
public abstract class CommandUsageException(string commandName, string message, Exception innerException = null)
	: Exception(message, innerException)
{
	/// <summary>
	/// The name of the command the error is about, as written on the command line, or <c>null</c> when the
	/// command line has no command name, as for an anonymous command.
	/// </summary>
	public string CommandName { get; } = commandName;
}