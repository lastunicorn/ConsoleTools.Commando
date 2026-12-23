using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using DustInTheWind.ConsoleTools.Commando.Tests.Routing;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Running;

/// <summary>
/// When the unknown arguments are ignored, nothing is reported, and the command runs.
/// </summary>
[Collection(nameof(ProcessStateCollection))]
public class Application_HavingUnknownArgumentAndIgnoreHandling_Tests : IAsyncLifetime
{
	private readonly CommandFactoryStub commandFactory = new();
	private readonly StringWriter outputWriter = new();
	private readonly StringWriter errorWriter = new();
	private TextWriter originalOutputWriter;
	private TextWriter originalErrorWriter;
	private int exitCode;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;
		originalOutputWriter = Console.Out;
		originalErrorWriter = Console.Error;
		Console.SetOut(outputWriter);
		Console.SetError(errorWriter);

		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(PriceCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		CommandExecutor commandExecutor = new(metadataContext, commandFactory, new ValueConverter(), cliSyntax);
		Application application = new(cliSyntax, commandResolver, commandExecutor, metadataContext)
		{
			UnknownArgumentHandling = UnknownArgumentHandling.Ignore
		};

		string[] args = ["price", "--vlaue", "2", "--value", "3"];
		exitCode = await application.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Console.SetOut(originalOutputWriter);
		Console.SetError(originalErrorWriter);
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenRun_ThenNothingIsWritten()
	{
		(outputWriter.ToString() + errorWriter.ToString()).Should().BeEmpty();
	}

	[Fact]
	public void WhenRun_ThenTheCommandIsExecutedWithTheKnownOption()
	{
		PriceCommand priceCommand = (PriceCommand)commandFactory.CreatedCommand;
		priceCommand.ValueWhenExecuted.Should().Be(3);
	}

	[Fact]
	public void WhenRun_ThenTheReturnedExitCodeIs0()
	{
		exitCode.Should().Be(0);
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand
	{
		[NamedParameter("value")]
		public int Value { get; set; }

		public int? ValueWhenExecuted { get; private set; }

		public Task Execute()
		{
			ValueWhenExecuted = Value;
			return Task.CompletedTask;
		}
	}
}