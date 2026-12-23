using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using DustInTheWind.ConsoleTools.Commando.Tests.Routing;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Running;

/// <summary>
/// When the unknown arguments are handled as an error, an operand too many is a usage error too, with nothing to
/// suggest.
/// </summary>
[Collection(nameof(ProcessStateCollection))]
public class Application_HavingUnknownOperandAndErrorHandling_Tests : IAsyncLifetime
{
	private readonly StringWriter errorWriter = new();
	private TextWriter originalErrorWriter;
	private int exitCode;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;
		originalErrorWriter = Console.Error;
		Console.SetError(errorWriter);

		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(PriceCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		CommandExecutor commandExecutor = new(metadataContext, new CommandFactoryStub(), new ValueConverter(), cliSyntax);
		Application application = new(cliSyntax, commandResolver, commandExecutor, metadataContext)
		{
			UnknownArgumentHandling = UnknownArgumentHandling.Error
		};

		string[] args = ["price", "--value", "3", "EUR"];
		exitCode = await application.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Console.SetError(originalErrorWriter);
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenRun_ThenTheErrorIsWrittenToStderr()
	{
		string[] lines = errorWriter.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
		lines.Should().Equal("Unknown argument: EUR.");
	}

	[Fact]
	public void WhenRun_ThenTheReturnedExitCodeIs2()
	{
		exitCode.Should().Be(2);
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