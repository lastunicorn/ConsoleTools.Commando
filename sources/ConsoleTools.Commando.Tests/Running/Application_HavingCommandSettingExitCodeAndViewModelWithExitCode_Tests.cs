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
/// The exit code of the view model replaces the one that the command set in <see cref="Environment.ExitCode"/>, 0
/// included.
/// </summary>
[Collection(nameof(ProcessStateCollection))]
public class Application_HavingCommandSettingExitCodeAndViewModelWithExitCode_Tests : IAsyncLifetime
{
	private int exitCode;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;

		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(SearchCommand)));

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
	public void WhenRun_ThenTheReturnedExitCodeIsTheOneOfTheViewModel()
	{
		exitCode.Should().Be(0);
	}

	[Fact]
	public void WhenRun_ThenEnvironmentExitCodeIsTheOneOfTheViewModel()
	{
		Environment.ExitCode.Should().Be(0);
	}

	[NamedCommand("search")]
	private class SearchCommand : IConsoleCommand<SearchViewModel>
	{
		public Task<SearchViewModel> Execute()
		{
			Environment.ExitCode = 5;
			return Task.FromResult(new SearchViewModel());
		}
	}

	private class SearchViewModel : IHasExitCode
	{
		public int ExitCode => 0;
	}
}