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
/// A command that implements <see cref="IConsoleCommand"/> is its own view model, so it chooses the exit code of the
/// run through <see cref="IHasExitCode"/>.
/// </summary>
[Collection(nameof(ProcessStateCollection))]
public class Application_HavingCommandWithExitCode_Tests : IAsyncLifetime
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
	public void WhenRun_ThenTheReturnedExitCodeIsTheOneOfTheCommand()
	{
		exitCode.Should().Be(4);
	}

	[Fact]
	public void WhenRun_ThenEnvironmentExitCodeIsTheOneOfTheCommand()
	{
		Environment.ExitCode.Should().Be(4);
	}

	[NamedCommand("search")]
	private class SearchCommand : IConsoleCommand, IHasExitCode
	{
		public int ExitCode { get; private set; }

		public Task Execute()
		{
			ExitCode = 4;
			return Task.CompletedTask;
		}
	}
}