using System.Globalization;
using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Conversion;

/// <summary>
/// The converter given to a parameter by its attribute converts its value, or each element of a collection, instead
/// of the converter of its type.
/// </summary>
public class ValueConverter_HavingParameterConverter_Tests
{
	private readonly ValueConverter valueConverter = new(new ValueConverterOptions
	{
		Converters = new Dictionary<Type, IValueConverter>
		{
			[typeof(long)] = new NegativeConverter()
		}
	});

	[Fact]
	public void WhenConverted_ThenTheConverterOfTheParameterIsUsed()
	{
		object value = Convert("size", "2k");
		value.Should().Be(2048L);
	}

	[Fact]
	public void WhenConvertedForACollection_ThenTheConverterOfTheParameterConvertsEachElement()
	{
		object value = Convert("sizes", "1k,3");
		value.Should().BeOfType<long[]>()
			.Which.Should().Equal(1024L, 3L);
	}

	[Fact]
	public void WhenConvertedForAParameterWithoutConverter_ThenTheConverterOfTheTypeIsUsed()
	{
		object value = Convert("limit", "5");
		value.Should().Be(-5L);
	}

	private object Convert(string parameterName, string value)
	{
		ParameterMetadata parameter = new CommandMetadata(typeof(CopyCommand)).EnumerateParameters()
			.Single(x => x.Name == parameterName);

		return valueConverter.Convert(parameter, [value]);
	}

	[NamedCommand("copy")]
	private class CopyCommand : IConsoleCommand
	{
		[NamedParameter("size", IsMandatory = false, Converter = typeof(SizeConverter))]
		public long Size { get; set; }

		[NamedParameter("sizes", IsMandatory = false, Converter = typeof(SizeConverter))]
		public long[] Sizes { get; set; }

		[NamedParameter("limit", IsMandatory = false)]
		public long Limit { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	private class SizeConverter : IValueConverter
	{
		public object Convert(string value, Type type, CultureInfo culture)
		{
			return value.EndsWith('k')
				? long.Parse(value[..^1], culture) * 1024
				: long.Parse(value, culture);
		}
	}

	private class NegativeConverter : IValueConverter
	{
		public object Convert(string value, Type type, CultureInfo culture)
		{
			return -long.Parse(value, culture);
		}
	}
}