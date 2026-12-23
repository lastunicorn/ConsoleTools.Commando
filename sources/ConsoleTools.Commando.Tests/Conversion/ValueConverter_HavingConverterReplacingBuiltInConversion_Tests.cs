using System.Globalization;
using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Conversion;

/// <summary>
/// A converter given for a type that Commando converts by itself replaces the built-in conversion, also for the
/// nullable form of the type.
/// </summary>
public class ValueConverter_HavingConverterReplacingBuiltInConversion_Tests
{
	private readonly ValueConverter valueConverter = new(new ValueConverterOptions
	{
		Converters = new Dictionary<Type, IValueConverter>
		{
			[typeof(DateTime)] = new EpochConverter(),
			[typeof(int)] = new WordNumberConverter()
		}
	});

	[Fact]
	public void WhenConvertedForTheType_ThenTheConverterIsUsed()
	{
		object value = Convert("since", "epoch");
		value.Should().Be(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc));
	}

	[Fact]
	public void WhenConvertedForTheNullableForm_ThenTheConverterOfTheTypeIsUsed()
	{
		object value = Convert("count", "three");
		value.Should().Be(3);
	}

	private object Convert(string parameterName, string value)
	{
		ParameterMetadata parameter = new CommandMetadata(typeof(BarsCommand)).EnumerateParameters()
			.Single(x => x.Name == parameterName);

		return valueConverter.Convert(parameter, [value]);
	}

	[NamedCommand("bars")]
	private class BarsCommand : IConsoleCommand
	{
		[NamedParameter("since", IsMandatory = false)]
		public DateTime Since { get; set; }

		[NamedParameter("count", IsMandatory = false)]
		public int? Count { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	private class EpochConverter : IValueConverter
	{
		public object Convert(string value, Type type, CultureInfo culture)
		{
			return value == "epoch"
				? DateTime.UnixEpoch
				: DateTime.Parse(value, culture);
		}
	}

	private class WordNumberConverter : IValueConverter
	{
		private static readonly string[] Words = ["zero", "one", "two", "three"];

		public object Convert(string value, Type type, CultureInfo culture)
		{
			return Array.IndexOf(Words, value);
		}
	}
}