using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Routing;

/// <summary>
/// In a group of short options, the flags come first, and the first letter that takes a value takes the rest.
/// </summary>
public class CommandRouter_HavingShortOptionsWithAttachedValue_Tests : IAsyncLifetime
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

		string[] args = ["head", "-fn5"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		await commandRouter.Execute(commandLine);
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenExecuted_ThenTheFlagIsSet()
	{
		HeadCommand headCommand = (HeadCommand)commandFactory.CreatedCommand;
		headCommand.Follow.Should().BeTrue();
	}

	[Fact]
	public void WhenExecuted_ThenTheOptionTakesTheRestOfTheGroup()
	{
		HeadCommand headCommand = (HeadCommand)commandFactory.CreatedCommand;
		headCommand.Lines.Should().Be(5);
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