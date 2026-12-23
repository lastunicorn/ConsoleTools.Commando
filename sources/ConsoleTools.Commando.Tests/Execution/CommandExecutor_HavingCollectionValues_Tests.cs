using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Execution;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Execution;

/// <summary>
/// The values of collection options of any type are split, converted and built as the type of the property asks.
/// </summary>
public class CommandExecutor_HavingCollectionValues_Tests : IAsyncLifetime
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

		string[] args = ["list", "--name", "a", "-n", "b,c", "--id", "1", "--id", "2;1", "--tag", "x"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);
		CommandBinding commandBinding = commandResolver.Resolve(commandLine);

		await commandExecutor.ExecuteAsync(commandBinding);
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenExecuted_ThenTheArrayHasAllTheElements()
	{
		ListCommand listCommand = (ListCommand)commandFactory.CreatedCommand;
		listCommand.Names.Should().Equal("a", "b", "c");
	}

	[Fact]
	public void WhenExecuted_ThenTheSetHasTheDistinctElements()
	{
		ListCommand listCommand = (ListCommand)commandFactory.CreatedCommand;
		listCommand.Ids.Should().BeEquivalentTo([1, 2]);
	}

	[Fact]
	public void WhenExecuted_ThenTheEnumerableHasTheElement()
	{
		ListCommand listCommand = (ListCommand)commandFactory.CreatedCommand;
		listCommand.Tags.Should().Equal("x");
	}

	[NamedCommand("list")]
	private class ListCommand : IConsoleCommand
	{
		[NamedParameter("name", ShortName = 'n')]
		public string[] Names { get; set; }

		[NamedParameter("id")]
		public ISet<int> Ids { get; set; }

		[NamedParameter("tag")]
		public IEnumerable<string> Tags { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}