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
/// By default, an argument that no parameter uses is reported as a warning, on stderr, and the command still runs.
/// </summary>
[Collection(nameof(ProcessStateCollection))]
public class Application_HavingUnknownArgument_Tests : IAsyncLifetime
{
	private readonly CommandFactoryStub commandFactory = new();
	private readonly StringWriter outputWriter = new();
	private readonly StringWriter errorWriter = new();
	private int exitCode;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;

		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(PriceCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		TextWriterConsoleOutput consoleOutput = new(outputWriter, errorWriter);
		CommandExecutor commandExecutor = new(metadataContext, commandFactory, new ValueConverter(), cliSyntax, consoleOutput);
		Application application = new(cliSyntax, commandResolver, commandExecutor, metadataContext, consoleOutput);

		string[] args = ["price", "--vlaue", "2", "--value", "3"];
		exitCode = await application.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenRun_ThenEachUnknownArgumentIsReportedToStderr()
	{
		string[] lines = errorWriter.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
		lines.Should().Equal("Unknown argument: --vlaue", "Unknown argument: 2");
	}

	[Fact]
	public void WhenRun_ThenNothingIsWrittenToStdout()
	{
		outputWriter.ToString().Should().BeEmpty();
	}

	[Fact]
	public void WhenRun_ThenTheCommandIsExecuted()
	{
		PriceCommand priceCommand = (PriceCommand)commandFactory.CreatedCommand;
		priceCommand.IsExecuted.Should().BeTrue();
	}

	[Fact]
	public void WhenRun_ThenTheReturnedExitCodeIs0()
	{
		exitCode.Should().Be(0);
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand
	{
		[NamedParameter("value")]
		public int Value { get; set; }

		public bool IsExecuted { get; private set; }

		public Task Execute()
		{
			IsExecuted = true;
			return Task.CompletedTask;
		}
	}
}