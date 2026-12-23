using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Execution;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using DustInTheWind.ConsoleTools.Commando.Tests.Execution;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Running;

[Collection(nameof(ProcessStateCollection))]
public class Application_HavingThrowingCommand_Tests : IAsyncLifetime
{
	private readonly StringWriter outputWriter = new();
	private readonly StringWriter errorWriter = new();
	private int exitCode;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;

		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(FailCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		TextWriterConsoleOutput consoleOutput = new(outputWriter, errorWriter);
		CommandExecutor commandExecutor = new(metadataContext, new CommandFactoryStub(), new ValueConverter(), cliSyntax, consoleOutput);
		Application application = new(cliSyntax, commandResolver, commandExecutor, metadataContext, consoleOutput);

		string[] args = { "fail" };
		exitCode = await application.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenRun_ThenTheReturnedExitCodeIs1()
	{
		exitCode.Should().Be(1);
	}

	[Fact]
	public void WhenRun_ThenEnvironmentExitCodeIs1()
	{
		Environment.ExitCode.Should().Be(1);
	}

	[Fact]
	public void WhenRun_ThenTheErrorIsWrittenToStderr()
	{
		errorWriter.ToString().Should().Contain("thrown by the command");
	}

	[Fact]
	public void WhenRun_ThenNothingIsWrittenToStdout()
	{
		outputWriter.ToString().Should().BeEmpty();
	}

	[NamedCommand("fail")]
	private class FailCommand : IConsoleCommand
	{
		public Task Execute()
		{
			throw new InvalidOperationException("thrown by the command");
		}
	}
}