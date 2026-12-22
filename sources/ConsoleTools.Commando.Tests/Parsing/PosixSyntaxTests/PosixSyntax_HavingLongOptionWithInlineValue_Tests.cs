using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing.PosixSyntaxTests;

public class PosixSyntax_HavingLongOptionWithInlineValue_Tests
{
	[Theory]
	[InlineData("--name1=value1")]
	[InlineData("--name1:value1")]
	public void WhenTokenized_ThenTheTokenIsALongOptionWithItsValue(string arg)
	{
		string[] args = [arg];

		PosixSyntax posixSyntax = new();
		TokenizedCommandLine commandLine = posixSyntax.Tokenize(args);

		commandLine.Tokens.Should().Equal(new OptionToken(arg, 0, "name1", NameForm.Long, "value1"));
	}
}