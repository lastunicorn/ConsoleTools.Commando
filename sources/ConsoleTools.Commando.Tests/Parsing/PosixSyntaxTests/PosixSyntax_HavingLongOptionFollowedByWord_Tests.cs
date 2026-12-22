using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing.PosixSyntaxTests;

public class PosixSyntax_HavingLongOptionFollowedByWord_Tests
{
	private readonly TokenizedCommandLine commandLine;

	public PosixSyntax_HavingLongOptionFollowedByWord_Tests()
	{
		// Whether "value1" is the value of the option or an operand depends on the type of the parameter.
		// The syntax does not know it, so it does not pair them: the core decides.

		string[] args = ["--name1", "value1"];

		PosixSyntax posixSyntax = new();
		commandLine = posixSyntax.Tokenize(args);
	}

	[Fact]
	public void WhenTokenized_ThenTheOptionAndTheWordAreSeparateTokens()
	{
		CommandLineToken[] expected =
		[
			new OptionToken("--name1", 0, "name1", NameForm.Long),
			new WordToken("value1", 1)
		];
		commandLine.Tokens.Should().Equal(expected);
	}
}