using DustInTheWind.ConsoleTools.Commando.Metadata;

namespace DustInTheWind.ConsoleTools.Commando.Execution;

/// <summary>
/// Creates the commands and the views, with their dependencies. The setup registers one that resolves them from the
/// dependency injection container.
/// </summary>
public interface ICommandFactory
{
	/// <summary>
	/// Creates an instance of the specified command.
	/// </summary>
	object CreateCommand(CommandMetadata commandMetadata);

	/// <summary>
	/// Creates an instance of the specified view.
	/// </summary>
	object CreateView(Type viewType);
}