using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing.PosixSyntaxTests;

public class PosixSyntax_HavingEndOfOptions_Tests
{
	private readonly TokenizedCommandLine commandLine;

	public PosixSyntax_HavingEndOfOptions_Tests()
	{
		string[] args = ["copy", "--force", "--", "notes.txt", "--name1", "--", "-x"];

		PosixSyntax posixSyntax = new();
		commandLine = posixSyntax.Tokenize(args);
	}

	[Fact]
	public void WhenTokenized_ThenEveryArgumentAfterTheFirstDoubleDashIsALiteral()
	{
		CommandLineToken[] expected =
		[
			new WordToken("copy", 0),
			new OptionToken("--force", 1, "force", NameForm.Long),
			new LiteralToken("notes.txt", 3),
			new LiteralToken("--name1", 4),
			new LiteralToken("--", 5),
			new LiteralToken("-x", 6)
		];
		commandLine.Tokens.Should().Equal(expected);
	}
}