using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing.PosixSyntaxTests;

public class PosixSyntax_HavingInlineValueContainingSeparators_Tests
{
	[Theory]
	[InlineData("--value=12:30", "12:30")]
	[InlineData("--value=C:\\data", "C:\\data")]
	[InlineData("--value:C:\\data", "C:\\data")]
	[InlineData("--value=https://example.com", "https://example.com")]
	[InlineData("--value=a=b", "a=b")]
	public void WhenTokenized_ThenTheNameEndsAtTheFirstSeparator(string arg, string expectedValue)
	{
		string[] args = [arg];

		PosixSyntax posixSyntax = new();
		TokenizedCommandLine commandLine = posixSyntax.Tokenize(args);

		commandLine.Tokens.Should().Equal(new OptionToken(arg, 0, "value", NameForm.Long, expectedValue));
	}
}