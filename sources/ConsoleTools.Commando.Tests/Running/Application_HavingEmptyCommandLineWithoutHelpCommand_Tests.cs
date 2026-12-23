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
/// An empty command line with no help command to run and no anonymous command is a usage error, not a bug.
/// </summary>
[Collection(nameof(ProcessStateCollection))]
public class Application_HavingEmptyCommandLineWithoutHelpCommand_Tests : IAsyncLifetime
{
	private readonly StringWriter errorWriter = new();
	private int exitCode;
	private bool unhandledExceptionRaised;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;

		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(PriceCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		TextWriterConsoleOutput consoleOutput = new(TextWriter.Null, errorWriter);
		CommandExecutor commandExecutor = new(metadataContext, new CommandFactoryStub(), new ValueConverter(), cliSyntax, consoleOutput);
		Application application = new(cliSyntax, commandResolver, commandExecutor, metadataContext, consoleOutput) { Name = "app" };
		application.UnhandledApplicationException += (_, _) => unhandledExceptionRaised = true;

		string[] args = [];
		exitCode = await application.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenRun_ThenTheReturnedExitCodeIs2()
	{
		exitCode.Should().Be(2);
	}

	[Fact]
	public void WhenRun_ThenTheUnhandledExceptionHandlerIsNotCalled()
	{
		unhandledExceptionRaised.Should().BeFalse();
	}

	[Fact]
	public void WhenRun_ThenOnlyTheMessageIsWrittenToStderr()
	{
		string[] lines = errorWriter.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
		lines.Should().Equal("Unknown Command.");
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand
	{
		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}