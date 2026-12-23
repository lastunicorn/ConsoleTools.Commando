using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Execution;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Execution;

/// <summary>
/// A list option given several times gets the elements of all its values, each one split at "," and ";".
/// </summary>
public class CommandExecutor_HavingListValues_Tests : IAsyncLifetime
{
	private readonly CommandFactoryStub commandFactory = new();

	public async ValueTask InitializeAsync()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(ListCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		TextWriterConsoleOutput consoleOutput = new(TextWriter.Null);
		CommandExecutor commandExecutor = new(metadataContext, commandFactory, new ValueConverter(), cliSyntax, consoleOutput);

		string[] args = ["list", "-n", "a", "--name", "b,c", "--id", "1;2", "--id", "3"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);
		CommandBinding commandBinding = commandResolver.Resolve(commandLine);

		await commandExecutor.ExecuteAsync(commandBinding);
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenExecuted_ThenTheListOfTextsHasAllTheElements()
	{
		ListCommand listCommand = (ListCommand)commandFactory.CreatedCommand;
		listCommand.Names.Should().Equal("a", "b", "c");
	}

	[Fact]
	public void WhenExecuted_ThenTheListOfNumbersHasAllTheElements()
	{
		ListCommand listCommand = (ListCommand)commandFactory.CreatedCommand;
		listCommand.Ids.Should().Equal(1, 2, 3);
	}

	[NamedCommand("list")]
	private class ListCommand : IConsoleCommand
	{
		[NamedParameter("name", ShortName = 'n')]
		public List<string> Names { get; set; }

		[NamedParameter("id")]
		public List<int> Ids { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}