using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Tests.Running;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

[Collection(nameof(ProcessStateCollection))]
public class ApplicationBuilder_HavingContainerFailure_Tests : IAsyncLifetime
{
	private readonly StringWriter outputWriter = new();
	private readonly StringWriter errorWriter = new();
	private int exitCode;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;

		InvalidOperationException containerException = new("A plug-in failed to load.");

		ApplicationBuilderStub applicationBuilder = new ApplicationBuilderStub { ContainerException = containerException }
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
	public void WhenRun_ThenTheErrorIsWrittenToStderr()
	{
		errorWriter.ToString().Should().Contain("A plug-in failed to load.");
	}

	[Fact]
	public void WhenRun_ThenNothingIsWrittenToStdout()
	{
		outputWriter.ToString().Should().BeEmpty();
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