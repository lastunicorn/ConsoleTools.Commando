using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Execution;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Execution;

/// <summary>
/// A view model can be of a value type.
/// </summary>
public class CommandExecutor_HavingViewModelOfValueType_Tests : IAsyncLifetime
{
	private readonly CommandFactoryStub commandFactory = new();

	public async ValueTask InitializeAsync()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(CountCommand)));
		metadataContext.Views.Add(new ViewMetadata(typeof(CountView)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		TextWriterConsoleOutput consoleOutput = new(TextWriter.Null);
		CommandExecutor commandExecutor = new(metadataContext, commandFactory, new ValueConverter(), cliSyntax, consoleOutput);

		string[] args = ["count"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);
		CommandBinding commandBinding = commandResolver.Resolve(commandLine);

		await commandExecutor.ExecuteAsync(commandBinding);
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenExecuted_ThenTheViewDisplaysTheViewModel()
	{
		CountView countView = (CountView)commandFactory.CreatedViews.Single();
		countView.DisplayedCount.Should().Be(42);
	}

	[NamedCommand("count")]
	private class CountCommand : IConsoleCommand<int>
	{
		public Task<int> Execute()
		{
			return Task.FromResult(42);
		}
	}

	private class CountView : IView<int>
	{
		public int DisplayedCount { get; private set; }

		public void Display(int viewModel)
		{
			DisplayedCount = viewModel;
		}
	}
}