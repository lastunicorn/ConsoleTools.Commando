using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing.PosixSyntaxTests;

public class PosixSyntax_HavingSeveralShortOptionsWithInlineValue_Tests
{
	[Theory]
	[InlineData("-abc=value1")]
	[InlineData("-abc:value1")]
	public void WhenTokenized_ThenTheTokenHoldsTheLettersAndTheValue(string arg)
	{
		string[] args = [arg];

		PosixSyntax posixSyntax = new();
		TokenizedCommandLine commandLine = posixSyntax.Tokenize(args);

		commandLine.Tokens.Should().Equal(new ShortOptionsToken(arg, 0, "abc", "value1"));
	}
}