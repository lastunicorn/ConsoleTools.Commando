using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Tests.Routing;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Running;

[Collection(nameof(ExitCodeCollection))]
public class Application_HavingInvalidParameterValueAndHandler_Tests : IAsyncLifetime
{
	private int exitCode;
	private Exception handledException;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;

		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(PriceCommand)));

		CommandRouter commandRouter = new(metadataContext, new CommandFactoryStub());
		Application application = new(new CliSyntax(), commandRouter);
		application.UnhandledApplicationException += (_, e) =>
		{
			handledException = e.Exception;
			e.IsHandled = true;
		};

		string[] args = { "price", "--value", "abc" };
		exitCode = await application.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenRun_ThenTheHandlerReceivesTheException()
	{
		handledException.Should().NotBeNull();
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

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand
	{
		[NamedParameter("value")]
		public int Value { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}