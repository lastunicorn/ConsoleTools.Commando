using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Routing;

/// <summary>
/// A list option given several times, by its name or its short name, takes the values of all of them.
/// </summary>
public class CommandRouter_HavingRepeatedListOption_Tests : IAsyncLifetime
{
	private readonly CommandFactoryStub commandFactory = new();
	private CommandCreatedEventArgs commandCreatedEventArgs;

	public async ValueTask InitializeAsync()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(ListCommand)));

		PosixSyntax cliSyntax = new();
		CommandRouter commandRouter = new(metadataContext, commandFactory, cliSyntax);
		commandRouter.CommandCreated += (_, e) => commandCreatedEventArgs = e;

		string[] args = ["list", "-n", "a", "--name", "b,c"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		await commandRouter.Execute(commandLine);
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenExecuted_ThenTheListHasAllTheValues()
	{
		ListCommand listCommand = (ListCommand)commandFactory.CreatedCommand;
		listCommand.Names.Should().Equal("a", "b", "c");
	}

	[Fact]
	public void WhenExecuted_ThenNoArgumentRemainsUnused()
	{
		commandCreatedEventArgs.UnusedArguments.Should().BeEmpty();
	}

	[NamedCommand("list")]
	private class ListCommand : IConsoleCommand
	{
		[NamedParameter("verbose", ShortName = 'v', IsMandatory = false)]
		public bool Verbose { get; set; }

		[NamedParameter("name", ShortName = 'n', IsMandatory = false)]
		public List<string> Names { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}