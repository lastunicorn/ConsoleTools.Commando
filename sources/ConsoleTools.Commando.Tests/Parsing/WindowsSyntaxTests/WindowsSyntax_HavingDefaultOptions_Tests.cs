using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing.WindowsSyntaxTests;

public class WindowsSyntax_HavingDefaultOptions_Tests
{
	private readonly WindowsSyntax windowsSyntax = new();

	[Fact]
	public void WhenComparingNames_ThenTheCaseDoesNotMatter()
	{
		windowsSyntax.NameComparer.Equals("value", "VALUE").Should().BeTrue();
	}

	[Fact]
	public void WhenFormattingName_ThenItStartsWithSlash()
	{
		windowsSyntax.FormatName("value").Should().Be("/value");
	}

	[Fact]
	public void WhenFormattingShortName_ThenItStartsWithSlash()
	{
		windowsSyntax.FormatShortName('v').Should().Be("/v");
	}

	[Fact]
	public void WhenFormattingMissingShortName_ThenItIsNull()
	{
		windowsSyntax.FormatShortName('\0').Should().BeNull();
	}

	[Fact]
	public void WhenGettingHelpOptionName_ThenItIsQuestionMark()
	{
		windowsSyntax.HelpOptionName.Should().Be("?");
	}

	[Fact]
	public void WhenGettingHelpOptionShortName_ThenThereIsNone()
	{
		windowsSyntax.HelpOptionShortName.Should().Be('\0');
	}
}