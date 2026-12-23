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
/// The handler receives the exception of a command with a view model as it was thrown, so it can react to its type.
/// </summary>
[Collection(nameof(ProcessStateCollection))]
public class Application_HavingThrowingCommandWithViewModelAndHandler_Tests : IAsyncLifetime
{
	private int exitCode;
	private Exception handledException;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;

		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(ImportCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		TextWriterConsoleOutput consoleOutput = new(TextWriter.Null);
		CommandExecutor commandExecutor = new(metadataContext, new CommandFactoryStub(), new ValueConverter(), cliSyntax, consoleOutput);
		Application application = new(cliSyntax, commandResolver, commandExecutor, metadataContext, consoleOutput);
		application.UnhandledApplicationException += (_, e) =>
		{
			handledException = e.Exception;
			e.IsHandled = true;
		};

		string[] args = ["import"];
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
		handledException.Should().BeOfType<InvalidDataException>()
			.Which.Message.Should().Be("The file is malformed.");
	}

	[Fact]
	public void WhenRun_ThenTheReturnedExitCodeIs1()
	{
		exitCode.Should().Be(1);
	}

	[NamedCommand("import")]
	private class ImportCommand : IConsoleCommand<ImportViewModel>
	{
		public Task<ImportViewModel> Execute()
		{
			throw new InvalidDataException("The file is malformed.");
		}
	}

	private class ImportViewModel
	{
	}
}