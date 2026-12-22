using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Routing;

/// <summary>
/// The word after "--" is an operand, and the flag before "--" does not take it.
/// </summary>
public class CommandRouter_HavingFlagBeforeEndOfOptions_Tests : IAsyncLifetime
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

		string[] args = ["copy", "--force", "--", "notes.txt"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		await commandRouter.Execute(commandLine);
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenExecuted_ThenTheFlagIsTrue()
	{
		CopyCommand copyCommand = (CopyCommand)commandFactory.CreatedCommand;
		copyCommand.Force.Should().BeTrue();
	}

	[Fact]
	public void WhenExecuted_ThenTheWordAfterTheFlagIsTheOperand()
	{
		CopyCommand copyCommand = (CopyCommand)commandFactory.CreatedCommand;
		copyCommand.File.Should().Be("notes.txt");
	}

	[Fact]
	public void WhenExecuted_ThenNoArgumentRemainsUnused()
	{
		commandCreatedEventArgs.UnusedArguments.Should().BeEmpty();
	}

	[NamedCommand("copy")]
	private class CopyCommand : IConsoleCommand
	{
		[NamedParameter("force", ShortName = 'f', IsMandatory = false)]
		public bool Force { get; set; }

		[AnonymousParameter(Order = 1)]
		public string File { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}