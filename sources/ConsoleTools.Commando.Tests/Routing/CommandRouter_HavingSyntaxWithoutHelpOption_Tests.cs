using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Routing;

/// <summary>
/// A syntax that does not implement the help option members has none.
/// </summary>
public class CommandRouter_HavingSyntaxWithoutHelpOption_Tests : IAsyncLifetime
{
	private readonly CommandFactoryStub commandFactory = new();
	private CommandCreatedEventArgs commandCreatedEventArgs;

	public async ValueTask InitializeAsync()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(ListCommand)));
		metadataContext.Commands.Add(new CommandMetadata(typeof(HelpCommand)));

		SyntaxWithoutHelpOption cliSyntax = new();
		CommandRouter commandRouter = new(metadataContext, commandFactory, cliSyntax);
		commandRouter.CommandCreated += (_, e) => commandCreatedEventArgs = e;

		string[] args = ["list", "--help"];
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
		commandCreatedEventArgs.UnusedArguments.Should().Equal("--help");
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

	private class SyntaxWithoutHelpOption : ICliSyntax
	{
		private readonly PosixSyntax posixSyntax = new();

		public StringComparer NameComparer => posixSyntax.NameComparer;

		public TokenizedCommandLine Tokenize(IReadOnlyList<string> args)
		{
			return posixSyntax.Tokenize(args);
		}

		public string FormatName(string name)
		{
			return posixSyntax.FormatName(name);
		}

		public string FormatShortName(char shortName)
		{
			return posixSyntax.FormatShortName(shortName);
		}
	}
}