using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Routing;

/// <summary>
/// A syntax whose help option is turned off treats it as an unknown option.
/// </summary>
public class CommandRouter_HavingHelpOptionTurnedOff_Tests : IAsyncLifetime
{
	private readonly CommandFactoryStub commandFactory = new();
	private CommandCreatedEventArgs commandCreatedEventArgs;

	public async ValueTask InitializeAsync()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(ListCommand)));
		metadataContext.Commands.Add(new CommandMetadata(typeof(HelpCommand)));

		PosixSyntax cliSyntax = new(new PosixSyntaxOptions { HelpOptionName = null, HelpOptionShortName = '\0' });
		CommandRouter commandRouter = new(metadataContext, commandFactory, cliSyntax);
		commandRouter.CommandCreated += (_, e) => commandCreatedEventArgs = e;

		string[] args = ["list", "--help", "-h"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		await commandRouter.Execute(commandLine);
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenExecuted_ThenTheCommandIsCreated()
	{
		commandFactory.CreatedCommand.Should().BeOfType<ListCommand>();
	}

	[Fact]
	public void WhenExecuted_ThenTheHelpOptionIsAnUnusedArgument()
	{
		commandCreatedEventArgs.UnusedArguments.Should().Equal("--help", "-h");
	}

	[NamedCommand("list")]
	private class ListCommand : IConsoleCommand
	{
		[NamedParameter("verbose", ShortName = 'v', IsMandatory = false)]
		public bool Verbose { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	[HelpCommand("help")]
	private class HelpCommand : IConsoleCommand
	{
		[AnonymousParameter(Order = 1, IsMandatory = false)]
		public string CommandName { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}