using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;
using Xunit;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Routing;

public class CommandRouter_HavingNamedCommandWithOperand_Tests : IAsyncLifetime
{
    private readonly CommandFactoryStub commandFactory = new();
    private CommandCreatedEventArgs commandCreatedEventArgs;

    public async Task InitializeAsync()
    {
        MetadataContext metadataContext = new();
        metadataContext.Commands.Add(new CommandMetadata(typeof(ReadCommand)));

        CommandRouter commandRouter = new(metadataContext, commandFactory);
        commandRouter.CommandCreated += (_, e) => commandCreatedEventArgs = e;

        string[] args = { "read", "file.txt" };
        XCommand xCommand = new CliSyntax().Parse(args);

        await commandRouter.Execute(xCommand);
    }

    public Task DisposeAsync()
    {
        return Task.CompletedTask;
    }

    [Fact]
    public void WhenExecuted_ThenTheNamedCommandIsCreated()
    {
        commandFactory.CreatedCommand.Should().BeOfType<ReadCommand>();
    }

    [Fact]
    public void WhenExecuted_ThenTheFirstOperandIsTheArgumentAfterTheName()
    {
        ReadCommand readCommand = (ReadCommand)commandFactory.CreatedCommand;
        readCommand.FilePath.Should().Be("file.txt");
    }

    [Fact]
    public void WhenExecuted_ThenNoOperandRemainsUnused()
    {
        commandCreatedEventArgs.UnusedOperands.Should().BeEmpty();
    }

    [NamedCommand("read")]
    private class ReadCommand : IConsoleCommand
    {
        [AnonymousParameter(Order = 1)]
        public string FilePath { get; set; }

        public Task Execute()
        {
            return Task.CompletedTask;
        }
    }
}
