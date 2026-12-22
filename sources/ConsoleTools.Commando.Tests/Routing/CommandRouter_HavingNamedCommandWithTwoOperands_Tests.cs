using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Routing;

public class CommandRouter_HavingNamedCommandWithTwoOperands_Tests : IAsyncLifetime
{
	private readonly CommandFactoryStub commandFactory = new();
	private CommandCreatedEventArgs commandCreatedEventArgs;

	public async ValueTask InitializeAsync()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(CopyCommand)));

		PosixSyntax cliSyntax = new();
		CommandRouter commandRouter = new(metadataContext, commandFactory, cliSyntax);
		commandRouter.CommandCreated += (_, e) => commandCreatedEventArgs = e;

		string[] args = { "copy", "source.txt", "destination.txt" };
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		await commandRouter.Execute(commandLine);
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenExecuted_ThenTheFirstOperandIsSet()
	{
		CopyCommand copyCommand = (CopyCommand)commandFactory.CreatedCommand;
		copyCommand.Source.Should().Be("source.txt");
	}

	[Fact]
	public void WhenExecuted_ThenTheSecondOperandIsSet()
	{
		CopyCommand copyCommand = (CopyCommand)commandFactory.CreatedCommand;
		copyCommand.Destination.Should().Be("destination.txt");
	}

	[Fact]
	public void WhenExecuted_ThenNoArgumentRemainsUnused()
	{
		commandCreatedEventArgs.UnusedArguments.Should().BeEmpty();
	}

	[NamedCommand("copy")]
	private class CopyCommand : IConsoleCommand
	{
		[AnonymousParameter(Order = 1)]
		public string Source { get; set; }

		[AnonymousParameter(Order = 2)]
		public string Destination { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}