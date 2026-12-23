using DustInTheWind.ConsoleTools.Commando.Tests.Running;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

[Collection(nameof(ProcessStateCollection))]
public class ApplicationBuilder_HavingContainerFailure_Tests : IAsyncLifetime
{
	private readonly StringWriter outputWriter = new();
	private TextWriter originalOutputWriter;
	private int exitCode;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;
		originalOutputWriter = Console.Out;
		Console.SetOut(outputWriter);

		ApplicationBuilderStub applicationBuilder = new()
		{
			ContainerException = new InvalidOperationException("A plug-in failed to load.")
		};

		string[] args = { "help" };
		exitCode = await applicationBuilder.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Console.SetOut(originalOutputWriter);
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenRun_ThenTheErrorIsWritten()
	{
		outputWriter.ToString().Should().Contain("A plug-in failed to load.");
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