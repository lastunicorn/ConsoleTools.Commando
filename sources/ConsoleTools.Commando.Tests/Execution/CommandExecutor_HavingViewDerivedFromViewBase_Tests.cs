using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Execution;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Execution;

/// <summary>
/// A view derived from <see cref="ViewBase{TViewModel}"/> writes to the console output of the executor, its errors and
/// warnings to stderr, though it declares no constructor that receives it.
/// </summary>
public class CommandExecutor_HavingViewDerivedFromViewBase_Tests : IAsyncLifetime
{
	private readonly CommandFactoryStub commandFactory = new();
	private readonly StringWriter outputWriter = new();
	private readonly StringWriter errorWriter = new();
	private TextWriterConsoleOutput consoleOutput;

	public async ValueTask InitializeAsync()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(PriceCommand)));
		metadataContext.Views.Add(new ViewMetadata(typeof(PriceView)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		consoleOutput = new TextWriterConsoleOutput(outputWriter, errorWriter);
		CommandExecutor commandExecutor = new(metadataContext, commandFactory, new ValueConverter(), cliSyntax, consoleOutput);

		string[] args = ["price"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);
		CommandBinding commandBinding = commandResolver.Resolve(commandLine);

		await commandExecutor.ExecuteAsync(commandBinding);
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenExecuted_ThenTheViewReceivesTheConsoleOutputOfTheExecutor()
	{
		PriceView priceView = (PriceView)commandFactory.CreatedViews[0];
		priceView.ConsoleOutput.Should().BeSameAs(consoleOutput);
	}

	[Fact]
	public void WhenExecuted_ThenTheValuesOfTheViewAreWrittenToStdout()
	{
		string[] lines = outputWriter.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
		lines.Should().Equal("Price: 3", "The price is old.");
	}

	[Fact]
	public void WhenExecuted_ThenTheWarningsAndTheErrorsOfTheViewAreWrittenToStderr()
	{
		string[] lines = errorWriter.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
		lines.Should().Equal("The market is closed.", "The quote failed.");
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand<PriceViewModel>
	{
		public Task<PriceViewModel> Execute()
		{
			PriceViewModel viewModel = new()
			{
				Value = 3
			};

			return Task.FromResult(viewModel);
		}
	}

	private class PriceViewModel
	{
		public int Value { get; init; }
	}

	private class PriceView : ViewBase<PriceViewModel>
	{
		public override void Display(PriceViewModel viewModel)
		{
			WriteValue("Price", viewModel.Value);
			WriteWarning("The market is closed.");
			WriteNote("The price is old.");
			WriteError("The quote failed.");
		}
	}
}