using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Execution;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Execution;

/// <summary>
/// A command that returns no view model has nothing to display.
/// </summary>
public class CommandExecutor_HavingNullViewModel_Tests : IAsyncLifetime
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
	public void WhenExecuted_ThenNoViewIsCreated()
	{
		commandFactory.CreatedViews.Should().BeEmpty();
	}

	[Fact]
	public void WhenExecuted_ThenNullIsReturned()
	{
		returnedViewModel.Should().BeNull();
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand<PriceViewModel>
	{
		public Task<PriceViewModel> Execute()
		{
			return Task.FromResult<PriceViewModel>(null);
		}
	}

	private class PriceViewModel
	{
	}

	private class PriceView : IView<PriceViewModel>
	{
		public void Display(PriceViewModel viewModel)
		{
		}
	}
}