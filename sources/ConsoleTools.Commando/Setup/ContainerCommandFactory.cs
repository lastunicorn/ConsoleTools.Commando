using DustInTheWind.ConsoleTools.Commando.Execution;
using DustInTheWind.ConsoleTools.Commando.Metadata;

namespace DustInTheWind.ConsoleTools.Commando.Setup;

/// <summary>
/// Creates the commands and the views through the dependency injection container, which resolves their
/// dependencies.
/// </summary>
internal class ContainerCommandFactory(Func<Type, object> resolve) : ICommandFactory
{
	private readonly Func<Type, object> resolve = resolve ?? throw new ArgumentNullException(nameof(resolve));

	public object CreateCommand(CommandMetadata commandMetadata)
	{
		switch (commandMetadata.CommandKind)
		{
			case CommandKind.None:
				throw new TypeIsNotCommandException(commandMetadata.Type);

			case CommandKind.WithoutViewModel:
			case CommandKind.WithViewModel:
				return resolve(commandMetadata.Type);

			default:
				throw new ArgumentOutOfRangeException();
		}
	}

	public object CreateView(Type viewType)
	{
		return resolve(viewType);
	}
}