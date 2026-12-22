using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing.WindowsSyntaxTests;

public class WindowsSyntax_HavingOption_Tests
{
	private readonly TokenizedCommandLine commandLine;

	public WindowsSyntax_HavingOption_Tests()
	{
		string[] args = ["/name1"];

		WindowsSyntax windowsSyntax = new();
		commandLine = windowsSyntax.Tokenize(args);
	}

	[Fact]
	public void WhenTokenized_ThenTheTokenIsAnOptionComparedWithBothNames()
	{
		commandLine.Tokens.Should().Equal(new OptionToken("/name1", 0, "name1", NameForm.Any));
	}
}