using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing.WindowsSyntaxTests;

public class WindowsSyntax_HavingCaseSensitiveNames_Tests
{
	[Fact]
	public void WhenComparingNames_ThenTheCaseMatters()
	{
		WindowsSyntax windowsSyntax = new(new WindowsSyntaxOptions { IgnoreCase = false });

		windowsSyntax.NameComparer.Equals("value", "VALUE").Should().BeFalse();
	}
}