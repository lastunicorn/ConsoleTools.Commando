using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

/// <summary>
/// A type given as the syntax is checked when it is given, not when the application is built.
/// </summary>
public class ApplicationBuilder_HavingTypeThatIsNotASyntax_Tests
{
	[Theory]
	[InlineData(typeof(string))]
	[InlineData(typeof(ICliSyntax))]
	[InlineData(typeof(AbstractSyntax))]
	public void WhenGivenAsSyntax_ThenThrowsArgumentException(Type syntaxType)
	{
		ApplicationBuilderStub applicationBuilder = new();

		Action action = () => applicationBuilder.UseSyntax(syntaxType);

		action.Should().Throw<ArgumentException>().WithParameterName("syntaxType");
	}

	private abstract class AbstractSyntax : PosixSyntax
	{
	}
}