using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Routing;

/// <summary>
/// A first word that names no command, when no anonymous command takes operands, is an unknown command.
/// </summary>
public class CommandRouter_HavingFirstWordThatIsNotACommandNameNorAnOperand_Tests : IAsyncLifetime
{
	private readonly CommandFactoryStub commandFactory = new();
	private Exception exception;

	public async ValueTask InitializeAsync()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(CopyCommand)));
		metadataContext.Commands.Add(new CommandMetadata(typeof(DefaultCommand)));

		PosixSyntax cliSyntax = new();
		CommandRouter commandRouter = new(metadataContext, commandFactory, cliSyntax);

		string[] args = ["cpoy", "--force"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		try
		{
			await commandRouter.Execute(commandLine);
		}
		catch (Exception ex)
		{
			exception = ex;
		}
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenExecuted_ThenUnknownCommandExceptionIsThrown()
	{
		exception.Should().BeOfType<UnknownCommandException>();
	}

	[Fact]
	public void WhenExecuted_ThenTheExceptionHasTheWordAsCommandName()
	{
		exception.As<UnknownCommandException>().CommandName.Should().Be("cpoy");
	}

	[Fact]
	public void WhenExecuted_ThenNoCommandIsCreated()
	{
		commandFactory.CreatedCommand.Should().BeNull();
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
	private class DefaultCommand : IConsoleCommand
	{
		[NamedParameter("force", IsMandatory = false)]
		public bool Force { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}