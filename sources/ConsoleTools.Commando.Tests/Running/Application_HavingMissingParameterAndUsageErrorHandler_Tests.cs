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
public class Application_HavingMissingParameterAndUsageErrorHandler_Tests : IAsyncLifetime
{
	private readonly StringWriter errorWriter = new();
	private int exitCode;
	private UsageErrorEventArgs usageErrorEventArgs;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;

		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(PriceCommand)));
		metadataContext.Commands.Add(new CommandMetadata(typeof(HelpCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		TextWriterConsoleOutput consoleOutput = new(TextWriter.Null, errorWriter);
		CommandExecutor commandExecutor = new(metadataContext, new CommandFactoryStub(), new ValueConverter(), cliSyntax, consoleOutput);
		Application application = new(cliSyntax, commandResolver, commandExecutor, metadataContext, consoleOutput) { Name = "app" };
		application.UsageError += (_, e) =>
		{
			usageErrorEventArgs = e;
			e.IsHandled = true;
		};

		string[] args = { "price" };
		exitCode = await application.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenRun_ThenTheHandlerReceivesAParameterMissingException()
	{
		usageErrorEventArgs.Exception.Should().BeOfType<ParameterMissingException>();
	}

	[Fact]
	public void WhenRun_ThenTheExceptionHasTheCommandName()
	{
		usageErrorEventArgs.Exception.CommandName.Should().Be("price");
	}

	[Fact]
	public void WhenRun_ThenTheExceptionHasTheNameOfTheMissingParameter()
	{
		usageErrorEventArgs.Exception.Should().BeOfType<ParameterMissingException>()
			.Which.ParameterNames.Should().Equal("--value");
	}

	[Fact]
	public void WhenRun_ThenNothingIsWrittenToStderr()
	{
		errorWriter.ToString().Should().BeEmpty();
	}

	[Fact]
	public void WhenRun_ThenTheReturnedExitCodeIs2()
	{
		exitCode.Should().Be(2);
	}

	[Fact]
	public void WhenRun_ThenEnvironmentExitCodeIs2()
	{
		Environment.ExitCode.Should().Be(2);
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

	[HelpCommand("help")]
	private class HelpCommand : IConsoleCommand
	{
		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}