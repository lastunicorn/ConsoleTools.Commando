using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Tests.Running;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

/// <summary>
/// With <c>RunAsync</c>, a mistake in the declaration of a command is reported as a failure while building the
/// application.
/// </summary>
[Collection(nameof(ProcessStateCollection))]
public class ApplicationBuilder_HavingInvalidCommandAndHandler_Tests : IAsyncLifetime
{
	private int exitCode;
	private Exception handledException;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;

		ApplicationBuilderStub applicationBuilder = new ApplicationBuilderStub()
			.RegisterCommandsFromAssemblyContaining(typeof(PriceCommand))
			.HandleExceptions((_, e) =>
			{
				handledException = e.Exception;
				e.IsHandled = true;
			});

		string[] args = ["price", "5"];
		exitCode = await applicationBuilder.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenRun_ThenTheHandlerReceivesCommandDeclarationException()
	{
		handledException.Should().BeOfType<CommandDeclarationException>();
	}

	[Fact]
	public void WhenRun_ThenTheReturnedExitCodeIs1()
	{
		exitCode.Should().Be(1);
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand
	{
		[AnonymousParameter]
		public int Value { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}