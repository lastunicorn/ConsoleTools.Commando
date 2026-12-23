using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

public class ApplicationBuilder_HavingBeenBuilt_Tests
{
	private readonly ApplicationBuilderStub applicationBuilder = new();

	public ApplicationBuilder_HavingBeenBuilt_Tests()
	{
		applicationBuilder.Build();
	}

	[Fact]
	public void WhenBuiltAgain_ThenThrowsInvalidOperationException()
	{
		Action action = () => applicationBuilder.Build();
		action.Should().Throw<InvalidOperationException>();
	}

	[Fact]
	public void WhenBuilt_ThenTheContainerIsNotDisposed()
	{
		applicationBuilder.Container.DisposeCount.Should().Be(0);
	}
}