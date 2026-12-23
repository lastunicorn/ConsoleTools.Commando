using System.Globalization;
using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Setup;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

public class ApplicationBuilder_HavingParsingCulture_Tests
{
	private readonly ApplicationBuilderStub applicationBuilder;

	public ApplicationBuilder_HavingParsingCulture_Tests()
	{
		applicationBuilder = new ApplicationBuilderStub()
			.UseParsingCulture(new CultureInfo("ro-RO"));

		applicationBuilder.Build();
	}

	[Fact]
	public void WhenBuilt_ThenTheValuesAreReadInThatCulture()
	{
		ValueConverter valueConverter = (ValueConverter)applicationBuilder.Container.Resolve(typeof(ValueConverter));
		valueConverter.Culture.Name.Should().Be("ro-RO");
	}

	[Fact]
	public void WhenBuilt_ThenTheValueConverterIsASingleInstance()
	{
		ServiceRegistration registration = applicationBuilder.Registrations.Single(x => x.ServiceType == typeof(ValueConverter));
		registration.Instance.Should().BeOfType<ValueConverter>();
	}

	[Fact]
	public void WhenSetToNull_ThenArgumentNullExceptionIsThrown()
	{
		ApplicationBuilderStub otherApplicationBuilder = new();

		Action action = () => otherApplicationBuilder.UseParsingCulture(null);

		action.Should().Throw<ArgumentNullException>();
	}
}