using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing.PosixSyntaxTests;

public class PosixSyntax_HavingSingleDash_Tests
{
	[Fact]
	public void WhenTokenized_ThenTheTokenIsAWord()
	{
		// A single "-" usually stands for the standard input or output.

		string[] args = ["-"];

		PosixSyntax posixSyntax = new();
		TokenizedCommandLine commandLine = posixSyntax.Tokenize(args);

		commandLine.Tokens.Should().Equal(new WordToken("-", 0));
	}
}