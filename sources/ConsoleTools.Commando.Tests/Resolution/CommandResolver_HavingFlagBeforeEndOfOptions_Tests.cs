using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// The word after "--" is an operand, and the flag before "--" does not take it.
/// </summary>
public class CommandResolver_HavingFlagBeforeEndOfOptions_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingFlagBeforeEndOfOptions_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(CopyCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["copy", "--force", "--", "notes.txt"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheFlagIsGivenWithoutValue()
	{
		commandBinding.GetOptionValues("force").Should().ContainSingle().Which.Should().BeNull();
	}

	[Fact]
	public void WhenResolved_ThenTheWordAfterTheFlagIsTheOperand()
	{
		commandBinding.GetOperandValues(1).Should().Equal("notes.txt");
	}

	[Fact]
	public void WhenResolved_ThenNoArgumentIsUnknown()
	{
		commandBinding.UnknownArguments.Should().BeEmpty();
	}

	[NamedCommand("copy")]
	private class CopyCommand : IConsoleCommand
	{
		[NamedParameter("force", ShortName = 'f', IsMandatory = false)]
		public bool Force { get; set; }

		[AnonymousParameter(Order = 1)]
		public string File { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}