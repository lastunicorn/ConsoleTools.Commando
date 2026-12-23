using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

public class ApplicationBuilder_HavingSyntaxType_Tests
{
	private readonly ApplicationBuilderStub applicationBuilder = new();

	public ApplicationBuilder_HavingSyntaxType_Tests()
	{
		applicationBuilder
			.UseSyntax<WindowsSyntax>()
			.Build();
	}

	[Fact]
	public void WhenBuilt_ThenTheContainerCreatesASyntaxOfThatType()
	{
		object syntax = applicationBuilder.Container.Resolve(typeof(ICliSyntax));
		syntax.Should().BeOfType<WindowsSyntax>();
	}

	[Fact]
	public void WhenBuilt_ThenTheContainerCreatesTheSyntaxOnce()
	{
		object syntax1 = applicationBuilder.Container.Resolve(typeof(ICliSyntax));
		object syntax2 = applicationBuilder.Container.Resolve(typeof(ICliSyntax));

		syntax1.Should().BeSameAs(syntax2);
	}
}