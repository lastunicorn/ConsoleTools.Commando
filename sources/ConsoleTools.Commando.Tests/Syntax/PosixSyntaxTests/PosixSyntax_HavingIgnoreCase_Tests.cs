using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Syntax.PosixSyntaxTests;

public class PosixSyntax_HavingIgnoreCase_Tests
{
	[Fact]
	public void WhenComparingNames_ThenTheCaseDoesNotMatter()
	{
		PosixSyntax posixSyntax = new(new PosixSyntaxOptions { IgnoreCase = true });

		posixSyntax.NameComparer.Equals("value", "VALUE").Should().BeTrue();
	}
}