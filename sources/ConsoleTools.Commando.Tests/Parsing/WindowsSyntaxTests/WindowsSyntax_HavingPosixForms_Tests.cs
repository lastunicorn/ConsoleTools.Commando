using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing.WindowsSyntaxTests;

public class WindowsSyntax_HavingPosixForms_Tests
{
	[Theory]
	[InlineData("--name1")]
	[InlineData("-n")]
	[InlineData("-abc")]
	[InlineData("--")]
	[InlineData("-5")]
	[InlineData("/")]
	public void WhenTokenized_ThenTheTokenIsAWord(string arg)
	{
		string[] args = [arg];

		WindowsSyntax windowsSyntax = new();
		TokenizedCommandLine commandLine = windowsSyntax.Tokenize(args);

		commandLine.Tokens.Should().Equal(new WordToken(arg, 0));
	}
}