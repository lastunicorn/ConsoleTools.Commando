using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Tests.Running;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

/// <summary>
/// A failure while disposing the container, after a run that already failed, is reported too, and the run keeps the
/// exit code of its first failure.
/// </summary>
[Collection(nameof(ProcessStateCollection))]
public class ApplicationBuilder_HavingDisposalFailureAfterUsageError_Tests : IAsyncLifetime
{
	private readonly InvalidOperationException disposeException = new("A file could not be flushed.");
	private readonly StringWriter errorWriter = new();
	private int exitCode;
	private UnhandledApplicationExceptionEventArgs unhandledExceptionEventArgs;
	private int handlerReceivedExitCode;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;

		ApplicationBuilderStub applicationBuilder = new ApplicationBuilderStub { DisposeException = disposeException }
			.UseConsoleOutput(new TextWriterConsoleOutput(TextWriter.Null, errorWriter))
			.HandleExceptions((_, e) =>
			{
				unhandledExceptionEventArgs = e;
				handlerReceivedExitCode = e.ExitCode;
			});

		string[] args = { "nosuchcommand" };
		exitCode = await applicationBuilder.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenRun_ThenTheHandlerReceivesTheDisposalException()
	{
		unhandledExceptionEventArgs.Exception.Should().BeSameAs(disposeException);
	}

	[Fact]
	public void WhenRun_ThenTheHandlerReceivesTheExitCodeOfTheUsageError()
	{
		handlerReceivedExitCode.Should().Be(2);
	}

	[Fact]
	public void WhenRun_ThenTheReturnedExitCodeIsTheOneOfTheUsageError()
	{
		exitCode.Should().Be(2);
	}

	[Fact]
	public void WhenRun_ThenEnvironmentExitCodeIsTheOneOfTheUsageError()
	{
		Environment.ExitCode.Should().Be(2);
	}

	[Fact]
	public void WhenRun_ThenTheDisposalFailureIsWrittenAfterTheUsageError()
	{
		string errors = errorWriter.ToString();

		int usageErrorIndex = errors.IndexOf("for the list of commands.", StringComparison.Ordinal);
		int disposalFailureIndex = errors.IndexOf("A file could not be flushed.", StringComparison.Ordinal);

		usageErrorIndex.Should().BeGreaterThanOrEqualTo(0);
		disposalFailureIndex.Should().BeGreaterThan(usageErrorIndex);
	}
}