using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// A syntax whose help option is turned off treats it as an unknown option.
/// </summary>
public class CommandResolver_HavingHelpOptionTurnedOff_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingHelpOptionTurnedOff_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(ListCommand)));
		metadataContext.Commands.Add(new CommandMetadata(typeof(HelpCommand)));

		PosixSyntax cliSyntax = new(new PosixSyntaxOptions { HelpOptionName = null, HelpOptionShortName = '\0' });
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["list", "--help", "-h"];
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
		commandBinding.UnknownArguments.Should().Equal("--help", "-h");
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