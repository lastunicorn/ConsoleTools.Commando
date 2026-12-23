using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Tests.Running;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

/// <summary>
/// The application writes its errors to the console output given to the builder, instead of the console of the
/// process.
/// </summary>
[Collection(nameof(ProcessStateCollection))]
public class ApplicationBuilder_HavingConsoleOutput_Tests : IAsyncLifetime
{
	private readonly StringWriter outputWriter = new();
	private readonly StringWriter errorWriter = new();
	private TextWriterConsoleOutput consoleOutput;
	private ApplicationBuilderStub applicationBuilder;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;

		consoleOutput = new TextWriterConsoleOutput(outputWriter, errorWriter);
		applicationBuilder = new ApplicationBuilderStub()
			.UseConsoleOutput(consoleOutput);

		string[] args = { "nosuchcommand" };
		await applicationBuilder.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenRun_ThenTheContainerReturnsThatOutput()
	{
		object containerOutput = applicationBuilder.Container.Resolve(typeof(IConsoleOutput));
		containerOutput.Should().BeSameAs(consoleOutput);
	}

	[Fact]
	public void WhenRun_ThenTheUsageErrorIsWrittenToItsStderr()
	{
		errorWriter.ToString().Should().Contain("Unknown Command.");
	}

	[Fact]
	public void WhenRun_ThenNothingIsWrittenToItsStdout()
	{
		outputWriter.ToString().Should().BeEmpty();
	}
}