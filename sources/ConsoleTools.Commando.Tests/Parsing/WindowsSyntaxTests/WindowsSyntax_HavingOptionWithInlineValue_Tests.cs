using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing.WindowsSyntaxTests;

public class WindowsSyntax_HavingOptionWithInlineValue_Tests
{
	[Theory]
	[InlineData("/name1:value1", "value1")]
	[InlineData("/name1=value1", "value1")]
	[InlineData("/path:C:\\data", "C:\\data")]
	[InlineData("/url:https://example.com", "https://example.com")]
	public void WhenTokenized_ThenTheNameEndsAtTheFirstSeparator(string arg, string expectedValue)
	{
		string[] args = [arg];

		WindowsSyntax windowsSyntax = new();
		TokenizedCommandLine commandLine = windowsSyntax.Tokenize(args);

		OptionToken optionToken = commandLine.Tokens.Should().ContainSingle()
			.Which.Should().BeOfType<OptionToken>().Subject;
		optionToken.InlineValue.Should().Be(expectedValue);
	}
}