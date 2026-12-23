using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Tests.Running;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

/// <summary>
/// A failure while disposing the container, after a successful run, reaches the exception handler, as a failure
/// while building the application does.
/// </summary>
[Collection(nameof(ProcessStateCollection))]
public class ApplicationBuilder_HavingDisposalFailureAndHandler_Tests : IAsyncLifetime
{
	private readonly InvalidOperationException disposeException = new("A file could not be flushed.");
	private readonly StringWriter errorWriter = new();
	private ApplicationBuilderStub applicationBuilder;
	private int exitCode;
	private object handlerSender;
	private UnhandledApplicationExceptionEventArgs unhandledExceptionEventArgs;
	private int handlerReceivedExitCode;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;

		applicationBuilder = new ApplicationBuilderStub { DisposeException = disposeException }
			.UseConsoleOutput(new TextWriterConsoleOutput(TextWriter.Null, errorWriter))
			.HandleExceptions((sender, e) =>
			{
				handlerSender = sender;
				unhandledExceptionEventArgs = e;
				handlerReceivedExitCode = e.ExitCode;
				e.IsHandled = true;
				e.ExitCode = 4;
			});

		string[] args = { "help" };
		exitCode = await applicationBuilder.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenRun_ThenTheHandlerReceivesTheException()
	{
		unhandledExceptionEventArgs.Exception.Should().BeSameAs(disposeException);
	}

	[Fact]
	public void WhenRun_ThenTheHandlerIsCalledByTheBuilder()
	{
		handlerSender.Should().BeSameAs(applicationBuilder);
	}

	[Fact]
	public void WhenRun_ThenTheHandlerReceivesExitCode1()
	{
		handlerReceivedExitCode.Should().Be(1);
	}

	[Fact]
	public void WhenRun_ThenTheReturnedExitCodeIsTheOneSetByTheHandler()
	{
		exitCode.Should().Be(4);
	}

	[Fact]
	public void WhenRun_ThenEnvironmentExitCodeIsTheOneSetByTheHandler()
	{
		Environment.ExitCode.Should().Be(4);
	}

	[Fact]
	public void WhenRun_ThenNothingIsWrittenToStderr()
	{
		errorWriter.ToString().Should().BeEmpty();
	}
}