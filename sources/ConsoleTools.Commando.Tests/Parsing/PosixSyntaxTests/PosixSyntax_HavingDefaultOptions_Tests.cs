using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing.PosixSyntaxTests;

public class PosixSyntax_HavingDefaultOptions_Tests
{
	private readonly PosixSyntax posixSyntax = new();

	[Fact]
	public void WhenComparingNames_ThenTheCaseMatters()
	{
		posixSyntax.NameComparer.Equals("value", "VALUE").Should().BeFalse();
	}

	[Fact]
	public void WhenFormattingName_ThenItStartsWithTwoDashes()
	{
		posixSyntax.FormatName("value").Should().Be("--value");
	}

	[Fact]
	public void WhenFormattingShortName_ThenItStartsWithOneDash()
	{
		posixSyntax.FormatShortName('v').Should().Be("-v");
	}

	[Fact]
	public void WhenFormattingMissingShortName_ThenItIsNull()
	{
		posixSyntax.FormatShortName('\0').Should().BeNull();
	}

	[Fact]
	public void WhenGettingHelpOptionName_ThenItIsHelp()
	{
		posixSyntax.HelpOptionName.Should().Be("help");
	}

	[Fact]
	public void WhenGettingHelpOptionShortName_ThenItIsH()
	{
		posixSyntax.HelpOptionShortName.Should().Be('h');
	}
}