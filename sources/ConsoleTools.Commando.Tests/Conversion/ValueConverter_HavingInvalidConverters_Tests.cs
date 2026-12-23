using System.Globalization;
using DustInTheWind.ConsoleTools.Commando.Conversion;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Conversion;

/// <summary>
/// A converter given for a collection type would never be used, since the elements of a collection are converted one
/// by one, and a converter cannot be <c>null</c>.
/// </summary>
public class ValueConverter_HavingInvalidConverters_Tests
{
	[Fact]
	public void WhenCreatedWithAConverterForACollectionType_ThenArgumentExceptionIsThrown()
	{
		ValueConverterOptions options = new()
		{
			Converters = new Dictionary<Type, IValueConverter>
			{
				[typeof(List<int>)] = new NumberConverter()
			}
		};

		Action action = () => _ = new ValueConverter(options);

		action.Should().Throw<ArgumentException>()
			.Which.Message.Should().Contain("System.Int32");
	}

	[Fact]
	public void WhenCreatedWithANullConverter_ThenArgumentExceptionIsThrown()
	{
		ValueConverterOptions options = new()
		{
			Converters = new Dictionary<Type, IValueConverter>
			{
				[typeof(int)] = null
			}
		};

		Action action = () => _ = new ValueConverter(options);

		action.Should().Throw<ArgumentException>();
	}

	private class NumberConverter : IValueConverter
	{
		public object Convert(string value, Type type, CultureInfo culture)
		{
			return int.Parse(value, culture);
		}
	}
}