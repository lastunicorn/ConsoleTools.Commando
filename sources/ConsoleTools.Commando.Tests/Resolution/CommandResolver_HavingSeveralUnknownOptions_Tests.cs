using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// With several unknown options, the suggestion is for the first one that has an option close enough.
/// </summary>
public class CommandResolver_HavingSeveralUnknownOptions_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingSeveralUnknownOptions_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(PriceCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["price", "--colour", "red", "--curency", "EUR", "--vlaue", "3"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheFirstUnknownOptionWithACloseNameIsSuggestedFor()
	{
		commandBinding.Suggestion.Should().Be("--currency");
	}

	[Fact]
	public void WhenResolved_ThenTheOptionsAndTheirWordsAreUnknownArguments()
	{
		commandBinding.UnknownArguments.Should().Equal("--colour", "red", "--curency", "EUR", "--vlaue", "3");
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand
	{
		[NamedParameter("value", IsMandatory = false)]
		public int Value { get; set; }

		[NamedParameter("currency", IsMandatory = false)]
		public string Currency { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}