using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Routing;

public class CommandRouter_HavingNamedCommandWithOperand_Tests : IAsyncLifetime
{
	private readonly CommandFactoryStub commandFactory = new();
	private CommandCreatedEventArgs commandCreatedEventArgs;

	public async ValueTask InitializeAsync()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(ReadCommand)));

		PosixSyntax cliSyntax = new();
		CommandRouter commandRouter = new(metadataContext, commandFactory, cliSyntax);
		commandRouter.CommandCreated += (_, e) => commandCreatedEventArgs = e;

		string[] args = { "read", "file.txt" };
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		await commandRouter.Execute(commandLine);
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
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
	public void WhenExecuted_ThenNoArgumentRemainsUnused()
	{
		commandCreatedEventArgs.UnusedArguments.Should().BeEmpty();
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