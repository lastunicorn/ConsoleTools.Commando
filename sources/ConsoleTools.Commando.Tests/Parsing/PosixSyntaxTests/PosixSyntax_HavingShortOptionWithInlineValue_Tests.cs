using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing.PosixSyntaxTests;

public class PosixSyntax_HavingShortOptionWithInlineValue_Tests
{
	[Theory]
	[InlineData("-n=value1")]
	[InlineData("-n:value1")]
	public void WhenTokenized_ThenTheTokenIsAShortOptionWithItsValue(string arg)
	{
		string[] args = [arg];

		PosixSyntax posixSyntax = new();
		TokenizedCommandLine commandLine = posixSyntax.Tokenize(args);

		commandLine.Tokens.Should().Equal(new OptionToken(arg, 0, "n", NameForm.Short, "value1"));
	}
}