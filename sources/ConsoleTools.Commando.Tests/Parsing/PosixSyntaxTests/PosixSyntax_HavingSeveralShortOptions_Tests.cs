using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing.PosixSyntaxTests;

public class PosixSyntax_HavingSeveralShortOptions_Tests
{
	[Theory]
	[InlineData("-abc", "abc")]
	[InlineData("-vvv", "vvv")]
	[InlineData("-n5", "n5")]
	public void WhenTokenized_ThenTheTokenHoldsAllTheLetters(string arg, string expectedLetters)
	{
		// Which letters are flags and which one takes the rest as its value depends on the parameters,
		// so the core expands them.

		string[] args = [arg];

		PosixSyntax posixSyntax = new();
		TokenizedCommandLine commandLine = posixSyntax.Tokenize(args);

		commandLine.Tokens.Should().Equal(new ShortOptionsToken(arg, 0, expectedLetters));
	}
}