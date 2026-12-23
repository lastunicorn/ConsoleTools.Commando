using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// A first word that names no command is the first operand of the anonymous command.
/// </summary>
public class CommandResolver_HavingFirstWordThatIsNotACommandName_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingFirstWordThatIsNotACommandName_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(CopyCommand)));
		metadataContext.Commands.Add(new CommandMetadata(typeof(OpenCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["notes.txt", "--force"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheAnonymousCommandIsChosen()
	{
		commandBinding.Command.Type.Should().Be(typeof(OpenCommand));
	}

	[Fact]
	public void WhenResolved_ThenTheFirstWordIsTheOperand()
	{
		commandBinding.GetOperandValues(1).Should().Equal("notes.txt");
	}

	[Fact]
	public void WhenResolved_ThenTheFlagIsGivenWithoutValue()
	{
		commandBinding.GetOptionValues("force").Should().ContainSingle().Which.Should().BeNull();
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