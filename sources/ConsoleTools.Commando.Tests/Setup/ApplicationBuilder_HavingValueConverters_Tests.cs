using System.Globalization;
using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

/// <summary>
/// The converters added to the builder convert the values of their types, in the parsing culture.
/// </summary>
public class ApplicationBuilder_HavingValueConverters_Tests
{
	private readonly ValueConverter valueConverter;
	private CultureInfo cultureOfTheFunction;

	public ApplicationBuilder_HavingValueConverters_Tests()
	{
		ApplicationBuilderStub applicationBuilder = new ApplicationBuilderStub()
			.UseParsingCulture(new CultureInfo("ro-RO"))
			.AddValueConverter((value, culture) =>
			{
				cultureOfTheFunction = culture;
				return new Money(decimal.Parse(value, culture));
			})
			.AddValueConverter(typeof(Size), new SizeConverter());

		applicationBuilder.Build();

		valueConverter = (ValueConverter)applicationBuilder.Container.Resolve(typeof(ValueConverter));
	}

	[Fact]
	public void WhenConverted_ThenTheFunctionConvertsTheValuesOfItsType()
	{
		object value = Convert("price", "1,5");
		value.Should().Be(new Money(1.5m));
	}

	[Fact]
	public void WhenConverted_ThenTheFunctionReceivesTheParsingCulture()
	{
		Convert("price", "1,5");
		cultureOfTheFunction.Name.Should().Be("ro-RO");
	}

	[Fact]
	public void WhenConverted_ThenTheConverterConvertsTheValuesOfItsType()
	{
		object value = Convert("size", "big");
		value.Should().Be(new Size(100));
	}

	[Fact]
	public void WhenAddedForACollectionType_ThenArgumentExceptionIsThrown()
	{
		ApplicationBuilderStub applicationBuilder = new();

		Action action = () => applicationBuilder.AddValueConverter(typeof(Size[]), new SizeConverter());

		action.Should().Throw<ArgumentException>();
	}

	[Fact]
	public void WhenAddedWithoutConverter_ThenArgumentNullExceptionIsThrown()
	{
		ApplicationBuilderStub applicationBuilder = new();

		Action action = () => applicationBuilder.AddValueConverter(typeof(Size), null);

		action.Should().Throw<ArgumentNullException>();
	}

	private object Convert(string parameterName, string value)
	{
		ParameterMetadata parameter = new CommandMetadata(typeof(PriceCommand)).EnumerateParameters()
			.Single(x => x.Name == parameterName);

		return valueConverter.Convert(parameter, [value]);
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand
	{
		[NamedParameter("price", IsMandatory = false)]
		public Money Price { get; set; }

		[NamedParameter("size", IsMandatory = false)]
		public Size Size { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	private record Money(decimal Amount);

	private record Size(int Value);

	private class SizeConverter : IValueConverter
	{
		public object Convert(string value, Type type, CultureInfo culture)
		{
			return new Size(value == "big" ? 100 : 1);
		}
	}
}