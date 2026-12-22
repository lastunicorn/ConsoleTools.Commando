using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Routing;

/// <summary>
/// An unknown letter in a group of short options is unused, written alone.
/// </summary>
public class CommandRouter_HavingUnknownShortOptionInGroup_Tests : IAsyncLifetime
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

		string[] args = ["list", "-vx"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		await commandRouter.Execute(commandLine);
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenExecuted_ThenTheKnownFlagIsSet()
	{
		ListCommand listCommand = (ListCommand)commandFactory.CreatedCommand;
		listCommand.Verbose.Should().BeTrue();
	}

	[Fact]
	public void WhenExecuted_ThenTheUnknownLetterRemainsUnused()
	{
		commandCreatedEventArgs.UnusedArguments.Should().Equal("-x");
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