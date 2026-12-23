using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// An option that is not a flag takes the next token as its value, even when it looks like an option.
/// </summary>
public class CommandResolver_HavingNegativeNumberAsOptionValue_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingNegativeNumberAsOptionValue_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(OffsetCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["offset", "--by", "-5"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheOptionTakesTheNegativeNumber()
	{
		commandBinding.GetOptionValues("by").Should().Equal("-5");
	}

	[Fact]
	public void WhenResolved_ThenNoArgumentIsUnknown()
	{
		commandBinding.UnknownArguments.Should().BeEmpty();
	}

	[NamedCommand("offset")]
	private class OffsetCommand : IConsoleCommand
	{
		[NamedParameter("by", ShortName = 'b')]
		public int By { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}