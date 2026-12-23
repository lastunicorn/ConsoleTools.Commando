using DustInTheWind.ConsoleTools.Commando.Execution;
using DustInTheWind.ConsoleTools.Commando.Metadata;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Execution;

internal class CommandFactoryStub : ICommandFactory
{
	public object CreatedCommand { get; private set; }

	public List<object> CreatedViews { get; } = [];

	public object CreateCommand(CommandMetadata commandMetadata)
	{
		CreatedCommand = Activator.CreateInstance(commandMetadata.Type);
		return CreatedCommand;
	}

	public object CreateView(Type viewType)
	{
		object view = Activator.CreateInstance(viewType);
		CreatedViews.Add(view);

		return view;
	}
}