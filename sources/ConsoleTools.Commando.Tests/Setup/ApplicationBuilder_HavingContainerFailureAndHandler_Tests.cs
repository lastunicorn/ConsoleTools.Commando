using DustInTheWind.ConsoleTools.Commando.Tests.Running;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

/// <summary>
/// A failure while building the application, like a service of the application that fails to load, is reported as
/// a failed run.
/// </summary>
[Collection(nameof(ProcessStateCollection))]
public class ApplicationBuilder_HavingContainerFailureAndHandler_Tests : IAsyncLifetime
{
	private readonly InvalidOperationException containerException = new("A plug-in failed to load.");
	private readonly StringWriter outputWriter = new();
	private TextWriter originalOutputWriter;
	private ApplicationBuilderStub applicationBuilder;
	private int exitCode;
	private object handlerSender;
	private UnhandledApplicationExceptionEventArgs unhandledExceptionEventArgs;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;
		originalOutputWriter = Console.Out;
		Console.SetOut(outputWriter);

		applicationBuilder = new ApplicationBuilderStub { ContainerException = containerException }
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
		Console.SetOut(originalOutputWriter);
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenRun_ThenTheHandlerReceivesTheException()
	{
		unhandledExceptionEventArgs.Exception.Should().BeSameAs(containerException);
	}

	[Fact]
	public void WhenRun_ThenTheHandlerIsCalledByTheBuilder()
	{
		handlerSender.Should().BeSameAs(applicationBuilder);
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

	[Fact]
	public void WhenRun_ThenNothingIsWritten()
	{
		outputWriter.ToString().Should().BeEmpty();
	}
}