using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

public class ApplicationBuilder_HavingUnknownArgumentHandling_Tests
{
	[Fact]
	public void WhenBuilt_ThenTheApplicationHandlesTheUnknownArgumentsAsSet()
	{
		Application application = new ApplicationBuilderStub()
			.HandleUnknownArguments(UnknownArgumentHandling.Error)
			.Build();

		application.UnknownArgumentHandling.Should().Be(UnknownArgumentHandling.Error);
	}

	[Fact]
	public void WhenSetToAnUndefinedValue_ThenArgumentOutOfRangeExceptionIsThrown()
	{
		ApplicationBuilderStub applicationBuilder = new();

		Action action = () => applicationBuilder.HandleUnknownArguments((UnknownArgumentHandling)42);

		action.Should().Throw<ArgumentOutOfRangeException>();
	}
}