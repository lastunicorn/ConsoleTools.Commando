using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;
using Xunit;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Routing;

/// <summary>
/// The anonymous command also matches the arguments, if the command name is considered its operand,
/// but the named command must take precedence.
/// </summary>
public class CommandRouter_HavingArgsStartingWithCommandName_Tests : IAsyncLifetime
{
    private readonly CommandFactoryStub commandFactory = new();
    private CommandCreatedEventArgs commandCreatedEventArgs;

    public async Task InitializeAsync()
    {
        MetadataContext metadataContext = new();
        metadataContext.Commands.Add(new CommandMetadata(typeof(DummyCommand)));
        metadataContext.Commands.Add(new CommandMetadata(typeof(DefaultCommand)));

        CommandRouter commandRouter = new(metadataContext, commandFactory);
        commandRouter.CommandCreated += (_, e) => commandCreatedEventArgs = e;

        string[] args = { "dummy", "-t", "hello" };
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
        commandFactory.CreatedCommand.Should().BeOfType<DummyCommand>();
    }

    [Fact]
    public void WhenExecuted_ThenTheOptionIsSet()
    {
        DummyCommand dummyCommand = (DummyCommand)commandFactory.CreatedCommand;
        dummyCommand.Text.Should().Be("hello");
    }

    [Fact]
    public void WhenExecuted_ThenNoOperandRemainsUnused()
    {
        commandCreatedEventArgs.UnusedOperands.Should().BeEmpty();
    }

    [NamedCommand("dummy")]
    private class DummyCommand : IConsoleCommand
    {
        [NamedParameter("text", ShortName = 't', IsMandatory = false)]
        public string Text { get; set; }

        [NamedParameter("flag", ShortName = 'f', IsMandatory = false)]
        public bool Flag { get; set; }

        public Task Execute()
        {
            return Task.CompletedTask;
        }
    }

    [AnonymousCommand]
    private class DefaultCommand : IConsoleCommand
    {
        [NamedParameter("text", ShortName = 't')]
        public string Text { get; set; }

        [AnonymousParameter(Order = 1, IsMandatory = false)]
        public string Path { get; set; }

        public Task Execute()
        {
            return Task.CompletedTask;
        }
    }
}
