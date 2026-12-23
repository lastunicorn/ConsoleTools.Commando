using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// Without a help command, the help option is an unknown option.
/// </summary>
public class CommandResolver_HavingHelpOptionWithoutHelpCommand_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingHelpOptionWithoutHelpCommand_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(ListCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["list", "--help"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheCommandIsChosen()
	{
		commandBinding.Command.Type.Should().Be(typeof(ListCommand));
	}

	[Fact]
	public void WhenResolved_ThenTheHelpOptionIsAnUnknownArgument()
	{
		commandBinding.UnknownArguments.Should().Equal("--help");
	}

	[NamedCommand("list")]
	private class ListCommand : IConsoleCommand
	{
		[NamedParameter("verbose", ShortName = 'v', IsMandatory = false)]
		public bool Verbose { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}