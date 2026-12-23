using DustInTheWind.ConsoleTools.Commando.Tests.Running;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

[Collection(nameof(ProcessStateCollection))]
public class ApplicationBuilder_HavingExceptionHandler_Tests : IAsyncLifetime
{
	private ApplicationBuilderStub applicationBuilder;
	private int exitCode;
	private object handlerSender;
	private UnhandledApplicationExceptionEventArgs unhandledExceptionEventArgs;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;

		applicationBuilder = new ApplicationBuilderStub { FailsToCreate = x => x.Name == "HelpCommand" }
			.HandleExceptions((sender, e) =>
			{
				handlerSender = sender;
				unhandledExceptionEventArgs = e;
				e.IsHandled = true;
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
	public void WhenRun_ThenTheHandlerReceivesTheExceptionOfTheRun()
	{
		unhandledExceptionEventArgs.Exception.Should().BeOfType<ServiceCreationException>();
	}

	[Fact]
	public void WhenRun_ThenTheHandlerIsCalledByTheApplication()
	{
		handlerSender.Should().BeOfType<Application>();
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