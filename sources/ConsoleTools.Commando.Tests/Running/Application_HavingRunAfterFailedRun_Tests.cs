using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Execution;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using DustInTheWind.ConsoleTools.Commando.Tests.Execution;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Running;

/// <summary>
/// A run starts from exit code 0, so a successful run that follows a failed one in the same process does not return
/// the code that the failed run left in <see cref="Environment.ExitCode"/>.
/// </summary>
[Collection(nameof(ProcessStateCollection))]
public class Application_HavingRunAfterFailedRun_Tests : IAsyncLifetime
{
	private int firstExitCode;
	private int secondExitCode;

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

		string[] failingArgs = ["nosuchcommand"];
		firstExitCode = await application.RunAsync(failingArgs);

		string[] args = ["price"];
		secondExitCode = await application.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenRun_ThenTheFirstRunFails()
	{
		firstExitCode.Should().Be(2);
	}

	[Fact]
	public void WhenRun_ThenTheReturnedExitCodeOfTheSecondRunIs0()
	{
		secondExitCode.Should().Be(0);
	}

	[Fact]
	public void WhenRun_ThenEnvironmentExitCodeIs0()
	{
		Environment.ExitCode.Should().Be(0);
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand
	{
		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}