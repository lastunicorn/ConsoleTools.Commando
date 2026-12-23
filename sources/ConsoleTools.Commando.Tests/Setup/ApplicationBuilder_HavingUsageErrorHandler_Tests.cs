using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Tests.Running;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

[Collection(nameof(ProcessStateCollection))]
public class ApplicationBuilder_HavingUsageErrorHandler_Tests : IAsyncLifetime
{
	private readonly StringWriter errorWriter = new();
	private ApplicationBuilderStub applicationBuilder;
	private int exitCode;
	private UsageErrorEventArgs usageErrorEventArgs;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;

		applicationBuilder = new ApplicationBuilderStub()
			.UseConsoleOutput(new TextWriterConsoleOutput(TextWriter.Null, errorWriter))
			.HandleUsageErrors((_, e) =>
			{
				usageErrorEventArgs = e;
				e.IsHandled = true;
				e.ExitCode = 5;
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
	public void WhenRun_ThenTheHandlerReceivesAnUnknownCommandException()
	{
		usageErrorEventArgs.Exception.Should().BeOfType<UnknownCommandException>();
	}

	[Fact]
	public void WhenRun_ThenTheReturnedExitCodeIsTheOneSetByTheHandler()
	{
		exitCode.Should().Be(5);
	}

	[Fact]
	public void WhenRun_ThenNothingIsWrittenToStderr()
	{
		errorWriter.ToString().Should().BeEmpty();
	}

	[Fact]
	public void WhenRun_ThenTheContainerIsDisposedOnce()
	{
		applicationBuilder.Container.DisposeCount.Should().Be(1);
	}
}