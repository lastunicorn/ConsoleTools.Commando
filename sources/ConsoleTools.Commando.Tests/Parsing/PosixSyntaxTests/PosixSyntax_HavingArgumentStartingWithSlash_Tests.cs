using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing.PosixSyntaxTests;

public class PosixSyntax_HavingArgumentStartingWithSlash_Tests
{
	[Theory]
	[InlineData("/home/me/file.csv")]
	[InlineData("/verbose")]
	[InlineData("/")]
	public void WhenTokenized_ThenTheTokenIsAWord(string arg)
	{
		string[] args = [arg];

		PosixSyntax posixSyntax = new();
		TokenizedCommandLine commandLine = posixSyntax.Tokenize(args);

		commandLine.Tokens.Should().Equal(new WordToken(arg, 0));
	}
}