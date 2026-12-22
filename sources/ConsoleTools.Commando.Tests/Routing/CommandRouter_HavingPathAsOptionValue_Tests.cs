using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Routing;

/// <summary>
/// With the POSIX syntax, an argument starting with "/" is a word, so an absolute path can be the value of an option.
/// </summary>
public class CommandRouter_HavingPathAsOptionValue_Tests : IAsyncLifetime
{
	private readonly CommandFactoryStub commandFactory = new();
	private CommandCreatedEventArgs commandCreatedEventArgs;

	public async ValueTask InitializeAsync()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(TextCommand)));

		PosixSyntax cliSyntax = new();
		CommandRouter commandRouter = new(metadataContext, commandFactory, cliSyntax);
		commandRouter.CommandCreated += (_, e) => commandCreatedEventArgs = e;

		string[] args = ["text", "--value", "/home/me/data"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		await commandRouter.Execute(commandLine);
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenExecuted_ThenTheOptionTakesThePath()
	{
		TextCommand textCommand = (TextCommand)commandFactory.CreatedCommand;
		textCommand.Value.Should().Be("/home/me/data");
	}

	[Fact]
	public void WhenExecuted_ThenNoArgumentRemainsUnused()
	{
		commandCreatedEventArgs.UnusedArguments.Should().BeEmpty();
	}

	[NamedCommand("text")]
	private class TextCommand : IConsoleCommand
	{
		[NamedParameter("value", ShortName = 'v')]
		public string Value { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}