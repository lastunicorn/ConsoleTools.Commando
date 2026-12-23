using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Execution;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using DustInTheWind.ConsoleTools.Commando.Tests.Execution;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Running;

/// <summary>
/// A view that implements <see cref="IView{TViewModel}"/> for two view models displays the one the command returns.
/// </summary>
[Collection(nameof(ProcessStateCollection))]
public class Application_HavingViewOfTwoViewModels_Tests : IAsyncLifetime
{
	private static readonly List<object> DisplayedViewModels = [];
	private int exitCode;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;
		DisplayedViewModels.Clear();

		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(CurrencyCommand)));
		metadataContext.Views.Add(new ViewMetadata(typeof(MarketView)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		TextWriterConsoleOutput consoleOutput = new(TextWriter.Null);
		CommandExecutor commandExecutor = new(metadataContext, new CommandFactoryStub(), new ValueConverter(), cliSyntax, consoleOutput);
		Application application = new(cliSyntax, commandResolver, commandExecutor, metadataContext, consoleOutput);

		string[] args = ["currency"];
		exitCode = await application.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenRun_ThenTheViewDisplaysTheViewModelOfTheCommand()
	{
		DisplayedViewModels.Should().ContainSingle()
			.Which.Should().BeOfType<CurrencyViewModel>();
	}

	[Fact]
	public void WhenRun_ThenTheReturnedExitCodeIs0()
	{
		exitCode.Should().Be(0);
	}

	[NamedCommand("currency")]
	private class CurrencyCommand : IConsoleCommand<CurrencyViewModel>
	{
		public Task<CurrencyViewModel> Execute()
		{
			return Task.FromResult(new CurrencyViewModel());
		}
	}

	private class MarketView : IView<PriceViewModel>, IView<CurrencyViewModel>
	{
		public void Display(PriceViewModel viewModel)
		{
			DisplayedViewModels.Add(viewModel);
		}

		public void Display(CurrencyViewModel viewModel)
		{
			DisplayedViewModels.Add(viewModel);
		}
	}

	private class PriceViewModel
	{
	}

	private class CurrencyViewModel
	{
	}
}