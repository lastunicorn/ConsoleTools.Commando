using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Routing;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Routing;

internal class CommandFactoryStub : ICommandFactory
{
    public object CreatedCommand { get; private set; }

    public object Create(CommandMetadata commandMetadata)
    {
        CreatedCommand = Activator.CreateInstance(commandMetadata.Type);
        return CreatedCommand;
    }

    public object CreateView(Type viewType)
    {
        return Activator.CreateInstance(viewType);
    }
}
