using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// The help option of an anonymous command runs the help command for all the commands, since the anonymous
/// command has no name to ask the help for.
/// </summary>
public class CommandResolver_HavingHelpOptionForAnonymousCommand_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingHelpOptionForAnonymousCommand_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(DefaultCommand)));
		metadataContext.Commands.Add(new CommandMetadata(typeof(HelpCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["--help"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheHelpCommandIsChosen()
	{
		commandBinding.Command.Type.Should().Be(typeof(HelpCommand));
	}

	[Fact]
	public void WhenResolved_ThenTheHelpIsForAllTheCommands()
	{
		commandBinding.GetOperandValues(1).Should().BeNull();
	}

	[AnonymousCommand]
	private class DefaultCommand : IConsoleCommand
	{
		[NamedParameter("verbose", IsMandatory = false)]
		public bool Verbose { get; set; }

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