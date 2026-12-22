using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Routing;

/// <summary>
/// A short option that takes a value takes the text after it as typed, separator included.
/// </summary>
public class CommandRouter_HavingShortOptionWithTextContainingSeparator_Tests : IAsyncLifetime
{
	private readonly CommandFactoryStub commandFactory = new();
	private CommandCreatedEventArgs commandCreatedEventArgs;

	public async ValueTask InitializeAsync()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(HeadCommand)));

		PosixSyntax cliSyntax = new();
		CommandRouter commandRouter = new(metadataContext, commandFactory, cliSyntax);
		commandRouter.CommandCreated += (_, e) => commandCreatedEventArgs = e;

		string[] args = ["head", "-Dkey=value"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		await commandRouter.Execute(commandLine);
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenExecuted_ThenTheOptionTakesTheWholeText()
	{
		HeadCommand headCommand = (HeadCommand)commandFactory.CreatedCommand;
		headCommand.Definition.Should().Be("key=value");
	}

	[Fact]
	public void WhenExecuted_ThenNoArgumentRemainsUnused()
	{
		commandCreatedEventArgs.UnusedArguments.Should().BeEmpty();
	}

	[NamedCommand("head")]
	private class HeadCommand : IConsoleCommand
	{
		[NamedParameter("follow", ShortName = 'f', IsMandatory = false)]
		public bool Follow { get; set; }

		[NamedParameter("lines", ShortName = 'n', IsMandatory = false)]
		public int Lines { get; set; }

		[NamedParameter("define", ShortName = 'D', IsMandatory = false)]
		public string Definition { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}