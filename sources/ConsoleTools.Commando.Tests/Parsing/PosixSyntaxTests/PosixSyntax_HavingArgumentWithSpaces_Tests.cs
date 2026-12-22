using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing.PosixSyntaxTests;

public class PosixSyntax_HavingArgumentWithSpaces_Tests
{
	[Theory]
	[InlineData("  padded  ")]
	[InlineData(" --name1")]
	public void WhenTokenized_ThenTheArgumentIsAWordKeptAsTyped(string arg)
	{
		// The shell removed the spaces that were not quoted, so the ones left are meant.

		string[] args = [arg];

		PosixSyntax posixSyntax = new();
		TokenizedCommandLine commandLine = posixSyntax.Tokenize(args);

		commandLine.Tokens.Should().Equal(new WordToken(arg, 0));
	}

	[Fact]
	public void WhenTokenized_ThenTheInlineValueIsKeptAsTyped()
	{
		string[] args = ["--name1=  padded  "];

		PosixSyntax posixSyntax = new();
		TokenizedCommandLine commandLine = posixSyntax.Tokenize(args);

		commandLine.Tokens.Should().Equal(new OptionToken("--name1=  padded  ", 0, "name1", NameForm.Long, "  padded  "));
	}
}