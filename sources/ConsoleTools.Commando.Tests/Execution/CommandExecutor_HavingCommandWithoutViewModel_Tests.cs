using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Execution;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Execution;

/// <summary>
/// A command without a view model is the view model of its views.
/// </summary>
public class CommandExecutor_HavingCommandWithoutViewModel_Tests : IAsyncLifetime
{
	private readonly CommandFactoryStub commandFactory = new();
	private object returnedViewModel;

	public async ValueTask InitializeAsync()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(PriceCommand)));
		metadataContext.Views.Add(new ViewMetadata(typeof(PriceView)));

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
	public void WhenExecuted_ThenTheViewDisplaysTheCommand()
	{
		PriceView priceView = (PriceView)commandFactory.CreatedViews.Single();
		priceView.DisplayedCommand.Should().BeSameAs(commandFactory.CreatedCommand);
	}

	[Fact]
	public void WhenExecuted_ThenTheCommandIsReturnedAsTheViewModel()
	{
		returnedViewModel.Should().BeSameAs(commandFactory.CreatedCommand);
	}

	[Fact]
	public void WhenExecuted_ThenTheViewDisplaysTheCommandAfterItIsExecuted()
	{
		PriceView priceView = (PriceView)commandFactory.CreatedViews.Single();
		priceView.WasCommandExecuted.Should().BeTrue();
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand
	{
		public bool IsExecuted { get; private set; }

		public Task Execute()
		{
			IsExecuted = true;
			return Task.CompletedTask;
		}
	}

	private class PriceView : IView<PriceCommand>
	{
		public PriceCommand DisplayedCommand { get; private set; }

		public bool WasCommandExecuted { get; private set; }

		public void Display(PriceCommand viewModel)
		{
			DisplayedCommand = viewModel;
			WasCommandExecuted = viewModel.IsExecuted;
		}
	}
}