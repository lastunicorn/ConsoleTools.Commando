using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// A first word that names no command, when no anonymous command takes operands, is an unknown command.
/// </summary>
public class CommandResolver_HavingFirstWordThatIsNotACommandNameNorAnOperand_Tests
{
	private readonly Exception exception;

	public CommandResolver_HavingFirstWordThatIsNotACommandNameNorAnOperand_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(CopyCommand)));
		metadataContext.Commands.Add(new CommandMetadata(typeof(DefaultCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["cpoy", "--force"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		try
		{
			commandResolver.Resolve(commandLine);
		}
		catch (Exception ex)
		{
			exception = ex;
		}
	}

	[Fact]
	public void WhenResolved_ThenUnknownCommandExceptionIsThrown()
	{
		exception.Should().BeOfType<UnknownCommandException>();
	}

	[Fact]
	public void WhenResolved_ThenTheExceptionHasTheWordAsCommandName()
	{
		exception.As<UnknownCommandException>().CommandName.Should().Be("cpoy");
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