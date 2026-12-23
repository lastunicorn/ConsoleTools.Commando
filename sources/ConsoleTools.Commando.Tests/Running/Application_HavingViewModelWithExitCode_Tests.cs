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
/// A view model that implements <see cref="IHasExitCode"/> chooses the exit code of the run, once it is displayed.
/// </summary>
[Collection(nameof(ProcessStateCollection))]
public class Application_HavingViewModelWithExitCode_Tests : IAsyncLifetime
{
	private int exitCode;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;

		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(SearchCommand)));
		metadataContext.Views.Add(new ViewMetadata(typeof(SearchView)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		TextWriterConsoleOutput consoleOutput = new(TextWriter.Null);
		CommandExecutor commandExecutor = new(metadataContext, new CommandFactoryStub(), new ValueConverter(), cliSyntax, consoleOutput);
		Application application = new(cliSyntax, commandResolver, commandExecutor, metadataContext, consoleOutput);

		string[] args = ["search"];
		exitCode = await application.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenRun_ThenTheReturnedExitCodeIsTheOneOfTheDisplayedViewModel()
	{
		exitCode.Should().Be(3);
	}

	[Fact]
	public void WhenRun_ThenEnvironmentExitCodeIsTheOneOfTheDisplayedViewModel()
	{
		Environment.ExitCode.Should().Be(3);
	}

	[NamedCommand("search")]
	private class SearchCommand : IConsoleCommand<SearchViewModel>
	{
		public Task<SearchViewModel> Execute()
		{
			return Task.FromResult(new SearchViewModel());
		}
	}

	/// <summary>
	/// Its exit code tells whether a view displayed it before it was read.
	/// </summary>
	private class SearchViewModel : IHasExitCode
	{
		public bool IsDisplayed { get; set; }

		public int ExitCode => IsDisplayed ? 3 : 99;
	}

	private class SearchView : IView<SearchViewModel>
	{
		public void Display(SearchViewModel viewModel)
		{
			viewModel.IsDisplayed = true;
		}
	}
}