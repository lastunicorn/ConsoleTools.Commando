using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Execution;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using DustInTheWind.ConsoleTools.Commando.Tests.Execution;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Running;

[Collection(nameof(ProcessStateCollection))]
public class Application_HavingSuccessfulCommand_Tests : IAsyncLifetime
{
	private int exitCode;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;

		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(PriceCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		TextWriterConsoleOutput consoleOutput = new(TextWriter.Null);
		CommandExecutor commandExecutor = new(metadataContext, new CommandFactoryStub(), new ValueConverter(), cliSyntax, consoleOutput);
		Application application = new(cliSyntax, commandResolver, commandExecutor, metadataContext, consoleOutput);

		string[] args = { "price", "--value", "10" };
		exitCode = await application.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenRun_ThenTheReturnedExitCodeIs0()
	{
		exitCode.Should().Be(0);
	}

	[Fact]
	public void WhenRun_ThenEnvironmentExitCodeIs0()
	{
		Environment.ExitCode.Should().Be(0);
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