using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Routing;

/// <summary>
/// "--v" is the name "v", not the short name 'v'.
/// </summary>
public class CommandRouter_HavingShortNameWrittenAsLongName_Tests : IAsyncLifetime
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

		string[] args = ["list", "--v"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		await commandRouter.Execute(commandLine);
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenExecuted_ThenTheFlagIsNotSet()
	{
		ListCommand listCommand = (ListCommand)commandFactory.CreatedCommand;
		listCommand.Verbose.Should().BeFalse();
	}

	[Fact]
	public void WhenExecuted_ThenTheOptionRemainsUnused()
	{
		commandCreatedEventArgs.UnusedArguments.Should().Equal("--v");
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