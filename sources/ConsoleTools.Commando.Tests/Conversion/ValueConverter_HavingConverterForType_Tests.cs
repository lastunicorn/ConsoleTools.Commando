using System.Globalization;
using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Conversion;

/// <summary>
/// A converter given for a type converts the values of that type, and the elements of the collections of it.
/// </summary>
public class ValueConverter_HavingConverterForType_Tests
{
	private readonly MoneyConverter moneyConverter = new();
	private readonly ValueConverter valueConverter;

	public ValueConverter_HavingConverterForType_Tests()
	{
		ValueConverterOptions options = new()
		{
			Converters = new Dictionary<Type, IValueConverter>
			{
				[typeof(Money)] = moneyConverter
			}
		};

		valueConverter = new ValueConverter(options);
	}

	[Fact]
	public void WhenConverted_ThenTheConverterOfTheTypeIsUsed()
	{
		object value = Convert("price", "1.5 EUR");
		value.Should().Be(new Money(1.5m, "EUR"));
	}

	[Fact]
	public void WhenConvertedForACollection_ThenTheConverterConvertsEachElement()
	{
		object value = Convert("prices", "1 EUR;2 USD");
		value.Should().BeOfType<List<Money>>()
			.Which.Should().Equal(new Money(1, "EUR"), new Money(2, "USD"));
	}

	[Fact]
	public void WhenConverted_ThenTheConverterReceivesTheTypeToConvertTo()
	{
		Convert("prices", "1 EUR");
		moneyConverter.LastType.Should().Be(typeof(Money));
	}

	[Fact]
	public void WhenConverted_ThenTheConverterReceivesTheParsingCulture()
	{
		Convert("price", "1 EUR");
		moneyConverter.LastCulture.Should().Be(CultureInfo.InvariantCulture);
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

		[NamedParameter("prices", IsMandatory = false)]
		public List<Money> Prices { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	private record Money(decimal Amount, string Currency);

	private class MoneyConverter : IValueConverter
	{
		public Type LastType { get; private set; }

		public CultureInfo LastCulture { get; private set; }

		public object Convert(string value, Type type, CultureInfo culture)
		{
			LastType = type;
			LastCulture = culture;

			string[] parts = value.Split(' ');
			return new Money(decimal.Parse(parts[0], culture), parts[1]);
		}
	}
}