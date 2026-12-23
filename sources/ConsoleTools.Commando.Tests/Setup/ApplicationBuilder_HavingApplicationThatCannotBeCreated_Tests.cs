using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Tests.Running;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

/// <summary>
/// The container is built, but fails to create the application. The run fails while building, and the container,
/// which may have created some services already, is disposed.
/// </summary>
[Collection(nameof(ProcessStateCollection))]
public class ApplicationBuilder_HavingApplicationThatCannotBeCreated_Tests : IAsyncLifetime
{
	private ApplicationBuilderStub applicationBuilder;
	private int exitCode;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;

		applicationBuilder = new ApplicationBuilderStub { FailsToCreate = x => x == typeof(Application) }
			.UseConsoleOutput(new TextWriterConsoleOutput(TextWriter.Null));

		string[] args = { "help" };
		exitCode = await applicationBuilder.RunAsync(args);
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
	public void WhenRun_ThenTheContainerIsDisposedOnce()
	{
		applicationBuilder.Container.DisposeCount.Should().Be(1);
	}
}