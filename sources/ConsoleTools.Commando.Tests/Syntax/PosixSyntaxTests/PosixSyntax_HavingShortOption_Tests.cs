using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Syntax.PosixSyntaxTests;

public class PosixSyntax_HavingShortOption_Tests
{
	private readonly TokenizedCommandLine commandLine;

	public PosixSyntax_HavingShortOption_Tests()
	{
		string[] args = ["-n"];

		PosixSyntax posixSyntax = new();
		commandLine = posixSyntax.Tokenize(args);
	}

	[Fact]
	public void WhenTokenized_ThenTheTokenIsAShortOptionWithoutValue()
	{
		commandLine.Tokens.Should().Equal(new OptionToken("-n", 0, "n", NameForm.Short));
	}
}