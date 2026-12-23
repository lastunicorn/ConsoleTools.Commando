using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// After "--", the help option is an operand.
/// </summary>
public class CommandResolver_HavingHelpOptionAfterEndOfOptions_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingHelpOptionAfterEndOfOptions_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(CopyCommand)));
		metadataContext.Commands.Add(new CommandMetadata(typeof(HelpCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["copy", "--", "--help"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheHelpOptionIsTheOperand()
	{
		commandBinding.GetOperandValues(1).Should().Equal("--help");
	}

	[NamedCommand("copy")]
	private class CopyCommand : IConsoleCommand
	{
		[AnonymousParameter(Order = 1)]
		public string File { get; set; }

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