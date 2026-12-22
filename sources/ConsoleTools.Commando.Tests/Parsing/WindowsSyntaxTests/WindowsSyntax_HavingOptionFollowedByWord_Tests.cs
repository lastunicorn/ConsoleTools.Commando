using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing.WindowsSyntaxTests;

public class WindowsSyntax_HavingOptionFollowedByWord_Tests
{
	private readonly TokenizedCommandLine commandLine;

	public WindowsSyntax_HavingOptionFollowedByWord_Tests()
	{
		string[] args = ["/name1", "value1"];

		WindowsSyntax windowsSyntax = new();
		commandLine = windowsSyntax.Tokenize(args);
	}

	[Fact]
	public void WhenTokenized_ThenTheOptionAndTheWordAreSeparateTokens()
	{
		CommandLineToken[] expected =
		[
			new OptionToken("/name1", 0, "name1", NameForm.Any),
			new WordToken("value1", 1)
		];
		commandLine.Tokens.Should().Equal(expected);
	}
}