using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// With the Windows syntax, "/?" runs the help command for the command named before it.
/// </summary>
public class CommandResolver_HavingWindowsHelpOption_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingWindowsHelpOption_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(PriceCommand)));
		metadataContext.Commands.Add(new CommandMetadata(typeof(HelpCommand)));

		WindowsSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["price", "/?"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheHelpCommandIsChosen()
	{
		commandBinding.Command.Type.Should().Be(typeof(HelpCommand));
	}

	[Fact]
	public void WhenResolved_ThenTheHelpIsForTheCommand()
	{
		commandBinding.GetOperandValues(1).Should().Equal("price");
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand
	{
		[NamedParameter("value", ShortName = 'v')]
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