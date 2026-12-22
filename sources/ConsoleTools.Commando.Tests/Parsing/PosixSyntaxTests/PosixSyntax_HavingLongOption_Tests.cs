using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing.PosixSyntaxTests;

public class PosixSyntax_HavingLongOption_Tests
{
	private readonly TokenizedCommandLine commandLine;

	public PosixSyntax_HavingLongOption_Tests()
	{
		string[] args = ["--name1"];

		PosixSyntax posixSyntax = new();
		commandLine = posixSyntax.Tokenize(args);
	}

	[Fact]
	public void WhenTokenized_ThenTheTokenIsALongOptionWithoutValue()
	{
		commandLine.Tokens.Should().Equal(new OptionToken("--name1", 0, "name1", NameForm.Long));
	}
}