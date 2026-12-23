using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// A flag takes its inline value.
/// </summary>
public class CommandResolver_HavingFlagWithInlineValue_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingFlagWithInlineValue_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(CopyCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["copy", "--force=false", "notes.txt"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheFlagHasItsInlineValue()
	{
		commandBinding.GetOptionValues("force").Should().Equal("false");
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