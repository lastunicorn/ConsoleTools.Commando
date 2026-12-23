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
public class Application_HavingThrowingCommandAndHandler_Tests : IAsyncLifetime
{
	private int exitCode;
	private Exception handledException;
	private bool usageErrorRaised;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;

		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(FailCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		TextWriterConsoleOutput consoleOutput = new(TextWriter.Null);
		CommandExecutor commandExecutor = new(metadataContext, new CommandFactoryStub(), new ValueConverter(), cliSyntax, consoleOutput);
		Application application = new(cliSyntax, commandResolver, commandExecutor, metadataContext, consoleOutput);
		application.UnhandledApplicationException += (_, e) =>
		{
			handledException = e.Exception;
			e.IsHandled = true;
		};
		application.UsageError += (_, _) => usageErrorRaised = true;

		string[] args = { "fail" };
		exitCode = await application.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenRun_ThenTheHandlerReceivesTheExceptionOfTheCommand()
	{
		handledException.Should().BeOfType<InvalidOperationException>();
	}

	[Fact]
	public void WhenRun_ThenTheUsageErrorHandlerIsNotCalled()
	{
		usageErrorRaised.Should().BeFalse();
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

	[NamedCommand("fail")]
	private class FailCommand : IConsoleCommand
	{
		public Task Execute()
		{
			throw new InvalidOperationException("thrown by the command");
		}
	}
}