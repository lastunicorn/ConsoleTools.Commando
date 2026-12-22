using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Routing;

/// <summary>
/// A first word that names no command is the first operand of the anonymous command.
/// </summary>
public class CommandRouter_HavingFirstWordThatIsNotACommandName_Tests : IAsyncLifetime
{
	private readonly CommandFactoryStub commandFactory = new();
	private CommandCreatedEventArgs commandCreatedEventArgs;

	public async ValueTask InitializeAsync()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(CopyCommand)));
		metadataContext.Commands.Add(new CommandMetadata(typeof(OpenCommand)));

		PosixSyntax cliSyntax = new();
		CommandRouter commandRouter = new(metadataContext, commandFactory, cliSyntax);
		commandRouter.CommandCreated += (_, e) => commandCreatedEventArgs = e;

		string[] args = ["notes.txt", "--force"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		await commandRouter.Execute(commandLine);
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenExecuted_ThenTheAnonymousCommandIsCreated()
	{
		commandFactory.CreatedCommand.Should().BeOfType<OpenCommand>();
	}

	[Fact]
	public void WhenExecuted_ThenTheFirstWordIsTheOperand()
	{
		OpenCommand openCommand = (OpenCommand)commandFactory.CreatedCommand;
		openCommand.File.Should().Be("notes.txt");
	}

	[Fact]
	public void WhenExecuted_ThenTheFlagIsSet()
	{
		OpenCommand openCommand = (OpenCommand)commandFactory.CreatedCommand;
		openCommand.Force.Should().BeTrue();
	}

	[NamedCommand("copy")]
	private class CopyCommand : IConsoleCommand
	{
		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	[AnonymousCommand]
	private class OpenCommand : IConsoleCommand
	{
		[AnonymousParameter(Order = 1)]
		public string File { get; set; }

		[NamedParameter("force", IsMandatory = false)]
		public bool Force { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}