using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Tests.Routing;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Running;

[Collection(nameof(ExitCodeCollection))]
public class Application_HavingThrowingCommandAndHandler_Tests : IAsyncLifetime
{
	private int exitCode;
	private Exception handledException;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;

		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(FailCommand)));

		CommandRouter commandRouter = new(metadataContext, new CommandFactoryStub());
		Application application = new(new CliSyntax(), commandRouter);
		application.UnhandledApplicationException += (_, e) =>
		{
			handledException = e.Exception;
			e.IsHandled = true;
		};

		string[] args = { "fail" };
		exitCode = await application.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenRun_ThenTheHandlerReceivesTheExceptionOfTheCommand()
	{
		handledException.Should().BeOfType<InvalidOperationException>();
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

	[NamedCommand("fail")]
	private class FailCommand : IConsoleCommand
	{
		public Task Execute()
		{
			throw new InvalidOperationException("thrown by the command");
		}
	}
}