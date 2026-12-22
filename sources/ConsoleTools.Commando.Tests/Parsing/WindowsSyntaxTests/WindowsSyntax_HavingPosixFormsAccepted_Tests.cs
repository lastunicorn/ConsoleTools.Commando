using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing.WindowsSyntaxTests;

public class WindowsSyntax_HavingPosixFormsAccepted_Tests
{
	private readonly TokenizedCommandLine commandLine;

	public WindowsSyntax_HavingPosixFormsAccepted_Tests()
	{
		string[] args = ["/name1:value1", "--name2", "-n", "-abc", "--", "/name3"];

		WindowsSyntax windowsSyntax = new(new WindowsSyntaxOptions { AcceptPosixForms = true });
		commandLine = windowsSyntax.Tokenize(args);
	}

	[Fact]
	public void WhenTokenized_ThenBothFormsAreOptionsUntilTheDoubleDash()
	{
		CommandLineToken[] expected =
		[
			new OptionToken("/name1:value1", 0, "name1", NameForm.Any, "value1"),
			new OptionToken("--name2", 1, "name2", NameForm.Long),
			new OptionToken("-n", 2, "n", NameForm.Short),
			new ShortOptionsToken("-abc", 3, "abc"),
			new LiteralToken("/name3", 5)
		];
		commandLine.Tokens.Should().Equal(expected);
	}
}