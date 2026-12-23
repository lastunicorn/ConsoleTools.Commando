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
/// When the unknown arguments are handled as an error, a misspelled option is a usage error that suggests the right
/// one, and the command does not run.
/// </summary>
[Collection(nameof(ProcessStateCollection))]
public class Application_HavingUnknownArgumentAndErrorHandling_Tests : IAsyncLifetime
{
	private readonly CommandFactoryStub commandFactory = new();
	private readonly StringWriter errorWriter = new();
	private int exitCode;
	private CommandUsageException usageError;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;

		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(PriceCommand)));
		metadataContext.Commands.Add(new CommandMetadata(typeof(HelpCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		TextWriterConsoleOutput consoleOutput = new(TextWriter.Null, errorWriter);
		CommandExecutor commandExecutor = new(metadataContext, commandFactory, new ValueConverter(), cliSyntax, consoleOutput);
		Application application = new(cliSyntax, commandResolver, commandExecutor, metadataContext, consoleOutput)
		{
			Name = "app",
			UnknownArgumentHandling = UnknownArgumentHandling.Error
		};
		application.UsageError += (_, e) => usageError = e.Exception;

		string[] args = ["price", "--vlaue", "2", "--value", "3"];
		exitCode = await application.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenRun_ThenTheUsageErrorIsUnknownArgumentException()
	{
		usageError.Should().BeOfType<UnknownArgumentException>();
	}

	[Fact]
	public void WhenRun_ThenTheUsageErrorHasTheUnknownArgumentsAsTyped()
	{
		usageError.As<UnknownArgumentException>().Arguments.Should().Equal("--vlaue", "2");
	}

	[Fact]
	public void WhenRun_ThenTheUsageErrorSuggestsTheClosestOption()
	{
		usageError.As<UnknownArgumentException>().Suggestion.Should().Be("--value");
	}

	[Fact]
	public void WhenRun_ThenTheErrorAndAHintToTheHelpOfTheCommandAreWrittenToStderr()
	{
		string[] lines = errorWriter.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
		lines.Should().Equal("Unknown arguments: --vlaue, 2. Did you mean --value?", "Run 'app help price' for its parameters.");
	}

	[Fact]
	public void WhenRun_ThenTheCommandIsNotCreated()
	{
		commandFactory.CreatedCommand.Should().BeNull();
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

	[HelpCommand("help")]
	private class HelpCommand : IConsoleCommand
	{
		[AnonymousParameter(Order = 1, IsMandatory = false)]
		public string CommandName { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}