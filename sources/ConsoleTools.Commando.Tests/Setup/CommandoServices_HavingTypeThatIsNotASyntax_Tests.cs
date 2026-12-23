using DustInTheWind.ConsoleTools.Commando.Setup;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

public class CommandoServices_HavingTypeThatIsNotASyntax_Tests
{
	[Theory]
	[InlineData(typeof(string))]
	[InlineData(typeof(ICliSyntax))]
	[InlineData(typeof(AbstractSyntax))]
	public void WhenCreated_ThenThrowsArgumentException(Type syntaxType)
	{
		Action action = () => CommandoServices.CreateRegistrations(syntaxType);
		action.Should().Throw<ArgumentException>().WithParameterName("syntaxType");
	}

	private abstract class AbstractSyntax : PosixSyntax
	{
	}
}