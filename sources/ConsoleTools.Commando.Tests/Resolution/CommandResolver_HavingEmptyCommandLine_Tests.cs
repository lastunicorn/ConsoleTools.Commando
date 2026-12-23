using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// An empty command line runs the help command, for all the commands, even when an anonymous command could run
/// without arguments.
/// </summary>
public class CommandResolver_HavingEmptyCommandLine_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingEmptyCommandLine_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(DefaultCommand)));
		metadataContext.Commands.Add(new CommandMetadata(typeof(HelpCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = [];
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
		commandBinding.Values.Should().BeEmpty();
	}

	[Fact]
	public void WhenResolved_ThenTheCommandLineHasNoCommandName()
	{
		commandBinding.CommandName.Should().BeNull();
	}

	[AnonymousCommand]
	private class DefaultCommand : IConsoleCommand
	{
		[NamedParameter("text", IsMandatory = false)]
		public string Text { get; set; }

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