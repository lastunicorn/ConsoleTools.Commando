using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

public class ApplicationBuilder_HavingSyntaxInstance_Tests
{
	private readonly WindowsSyntax windowsSyntax = new(new WindowsSyntaxOptions { AcceptPosixForms = true });
	private readonly ApplicationBuilderStub applicationBuilder = new();

	public ApplicationBuilder_HavingSyntaxInstance_Tests()
	{
		applicationBuilder
			.UseSyntax(windowsSyntax)
			.Build();
	}

	[Fact]
	public void WhenBuilt_ThenTheContainerReturnsThatSyntax()
	{
		object syntax = applicationBuilder.Container.Resolve(typeof(ICliSyntax));
		syntax.Should().BeSameAs(windowsSyntax);
	}
}