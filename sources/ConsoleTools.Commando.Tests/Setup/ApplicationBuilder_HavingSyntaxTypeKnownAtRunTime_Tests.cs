using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

/// <summary>
/// A syntax given by a <see cref="Type"/>, known only at run time, is created by the container, like one given as a
/// type argument.
/// </summary>
public class ApplicationBuilder_HavingSyntaxTypeKnownAtRunTime_Tests
{
	private readonly ApplicationBuilderStub applicationBuilder = new();

	public ApplicationBuilder_HavingSyntaxTypeKnownAtRunTime_Tests()
	{
		Type syntaxType = typeof(WindowsSyntax);

		applicationBuilder
			.UseSyntax(syntaxType)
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