using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Execution;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Execution;

/// <summary>
/// The view model returned by the command is displayed by the views of exactly its type, not by the views of a base
/// type, nor of another type.
/// </summary>
public class CommandExecutor_HavingViewModel_Tests : IAsyncLifetime
{
	private readonly CommandFactoryStub commandFactory = new();
	private object returnedViewModel;

	public async ValueTask InitializeAsync()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(PriceCommand)));
		metadataContext.Views.Add(new ViewMetadata(typeof(PriceView)));
		metadataContext.Views.Add(new ViewMetadata(typeof(QuoteView)));
		metadataContext.Views.Add(new ViewMetadata(typeof(CurrencyView)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		TextWriterConsoleOutput consoleOutput = new(TextWriter.Null);
		CommandExecutor commandExecutor = new(metadataContext, commandFactory, new ValueConverter(), cliSyntax, consoleOutput);

		string[] args = ["price"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);
		CommandBinding commandBinding = commandResolver.Resolve(commandLine);

		returnedViewModel = await commandExecutor.ExecuteAsync(commandBinding);
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenExecuted_ThenOnlyTheViewOfTheViewModelIsCreated()
	{
		commandFactory.CreatedViews.Should().ContainSingle()
			.Which.Should().BeOfType<PriceView>();
	}

	[Fact]
	public void WhenExecuted_ThenTheViewDisplaysTheViewModelOfTheCommand()
	{
		PriceView priceView = (PriceView)commandFactory.CreatedViews[0];
		priceView.DisplayedViewModel.Value.Should().Be(3);
	}

	[Fact]
	public void WhenExecuted_ThenTheViewModelIsReturned()
	{
		PriceView priceView = (PriceView)commandFactory.CreatedViews[0];
		returnedViewModel.Should().BeSameAs(priceView.DisplayedViewModel);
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

	private class QuoteViewModel
	{
	}

	private class PriceViewModel : QuoteViewModel
	{
		public int Value { get; init; }
	}

	private class CurrencyViewModel
	{
	}

	private class PriceView : IView<PriceViewModel>
	{
		public PriceViewModel DisplayedViewModel { get; private set; }

		public void Display(PriceViewModel viewModel)
		{
			DisplayedViewModel = viewModel;
		}
	}

	private class QuoteView : IView<QuoteViewModel>
	{
		public void Display(QuoteViewModel viewModel)
		{
		}
	}

	private class CurrencyView : IView<CurrencyViewModel>
	{
		public void Display(CurrencyViewModel viewModel)
		{
		}
	}
}