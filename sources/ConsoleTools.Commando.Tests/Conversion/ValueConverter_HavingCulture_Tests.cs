using System.Globalization;
using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Conversion;

/// <summary>
/// The options can choose the culture in which the values are read, like a German one, whose decimal separator is a
/// comma.
/// </summary>
public class ValueConverter_HavingCulture_Tests
{
	private readonly ValueConverter valueConverter = new(new ValueConverterOptions
	{
		Culture = new CultureInfo("de-DE")
	});

	[Fact]
	public void WhenCreated_ThenTheCultureIsTheOneOfTheOptions()
	{
		valueConverter.Culture.Name.Should().Be("de-DE");
	}

	[Fact]
	public void WhenConverted_ThenACommaIsTheDecimalSeparator()
	{
		object value = Convert("1,5");
		value.Should().Be(1.5m);
	}

	[Fact]
	public void WhenConverted_ThenAPointIsNotTheDecimalSeparator()
	{
		Action action = () => Convert("1.5");
		action.Should().Throw<InvalidParameterValueException>();
	}

	private object Convert(string value)
	{
		ParameterMetadata parameter = new CommandMetadata(typeof(PriceCommand)).EnumerateParameters()
			.Single();

		return valueConverter.Convert(parameter, [value]);
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand
	{
		[NamedParameter("price")]
		public decimal Price { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}