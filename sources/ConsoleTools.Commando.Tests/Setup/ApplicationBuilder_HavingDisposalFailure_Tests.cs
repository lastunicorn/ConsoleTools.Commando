using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Tests.Running;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

/// <summary>
/// A successful run whose container fails to dispose, as a disposable service of the application could, ends as a
/// failed run.
/// </summary>
[Collection(nameof(ProcessStateCollection))]
public class ApplicationBuilder_HavingDisposalFailure_Tests : IAsyncLifetime
{
	private readonly StringWriter outputWriter = new();
	private readonly StringWriter errorWriter = new();
	private int exitCode;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;

		InvalidOperationException disposeException = new("A file could not be flushed.");

		ApplicationBuilderStub applicationBuilder = new ApplicationBuilderStub { DisposeException = disposeException }
			.UseConsoleOutput(new TextWriterConsoleOutput(outputWriter, errorWriter));

		string[] args = { "help" };
		exitCode = await applicationBuilder.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenRun_ThenTheCommandRan()
	{
		outputWriter.ToString().Should().Contain("Display more details about the available commands.");
	}

	[Fact]
	public void WhenRun_ThenTheErrorIsWrittenToStderr()
	{
		errorWriter.ToString().Should().Contain("A file could not be flushed.");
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
}