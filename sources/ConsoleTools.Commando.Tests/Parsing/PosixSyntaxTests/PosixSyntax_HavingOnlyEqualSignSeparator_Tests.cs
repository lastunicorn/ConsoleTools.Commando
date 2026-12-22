using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing.PosixSyntaxTests;

public class PosixSyntax_HavingOnlyEqualSignSeparator_Tests
{
	private readonly PosixSyntax posixSyntax = new(new PosixSyntaxOptions { ValueSeparators = ['='] });

	[Fact]
	public void WhenTokenizedWithEqualSign_ThenTheValueIsSeparated()
	{
		string[] args = ["--name1=value1"];

		TokenizedCommandLine commandLine = posixSyntax.Tokenize(args);

		commandLine.Tokens.Should().Equal(new OptionToken("--name1=value1", 0, "name1", NameForm.Long, "value1"));
	}

	[Fact]
	public void WhenTokenizedWithColon_ThenTheColonIsPartOfTheName()
	{
		string[] args = ["--name1:value1"];

		TokenizedCommandLine commandLine = posixSyntax.Tokenize(args);

		commandLine.Tokens.Should().Equal(new OptionToken("--name1:value1", 0, "name1:value1", NameForm.Long));
	}
}