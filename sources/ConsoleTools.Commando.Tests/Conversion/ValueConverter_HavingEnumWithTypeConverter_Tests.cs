using System.ComponentModel;
using System.Globalization;
using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Conversion;

/// <summary>
/// An enum declared with a <see cref="TypeConverter"/> of its own is converted by it, instead of by the names of its
/// values.
/// </summary>
public class ValueConverter_HavingEnumWithTypeConverter_Tests
{
	private readonly ValueConverter valueConverter = new();

	[Fact]
	public void WhenConverted_ThenTheTypeConverterOfTheEnumConvertsTheValue()
	{
		object result = Convert("level", "2");
		result.Should().Be(Level.High);
	}

	[Fact]
	public void WhenConverted_ThenTheExceptionOfTheTypeConverterMakesTheValueInvalid()
	{
		Action action = () => Convert("level", "High");
		action.Should().Throw<InvalidParameterValueException>();
	}

	private object Convert(string parameterName, string value)
	{
		ParameterMetadata parameter = new CommandMetadata(typeof(AlertCommand)).EnumerateParameters()
			.Single(x => x.Name == parameterName);

		return valueConverter.Convert(parameter, [value]);
	}

	[NamedCommand("alert")]
	private class AlertCommand : IConsoleCommand
	{
		[NamedParameter("level")]
		public Level Level { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	[TypeConverter(typeof(LevelConverter))]
	private enum Level
	{
		Low,
		Medium,
		High
	}

	private class LevelConverter : TypeConverter
	{
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			return (Level)int.Parse((string)value, culture);
		}
	}
}