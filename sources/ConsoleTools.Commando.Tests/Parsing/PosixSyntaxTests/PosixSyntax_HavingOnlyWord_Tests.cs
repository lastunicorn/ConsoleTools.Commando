using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing.PosixSyntaxTests;

public class PosixSyntax_HavingOnlyWord_Tests
{
	[Theory]
	[InlineData("read")]
	[InlineData("write")]
	public void WhenTokenized_ThenTheTokenIsAWord(string word)
	{
		string[] args = [word];

		PosixSyntax posixSyntax = new();
		TokenizedCommandLine commandLine = posixSyntax.Tokenize(args);

		commandLine.Tokens.Should().Equal(new WordToken(word, 0));
	}

	[Fact]
	public void WhenTokenized_ThenTheArgsAreKept()
	{
		string[] args = ["read"];

		PosixSyntax posixSyntax = new();
		TokenizedCommandLine commandLine = posixSyntax.Tokenize(args);

		commandLine.Args.Should().Equal("read");
	}
}