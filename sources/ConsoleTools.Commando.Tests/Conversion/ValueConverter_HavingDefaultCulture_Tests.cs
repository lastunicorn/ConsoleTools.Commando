using System.Globalization;
using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Conversion;

/// <summary>
/// By default, the values are read in the invariant culture, whatever the current culture of the machine: here a
/// German one, whose decimal separator is a comma.
/// </summary>
public class ValueConverter_HavingDefaultCulture_Tests
{
	private readonly ValueConverter valueConverter = new();

	[Fact]
	public void WhenCreated_ThenTheCultureIsTheInvariantOne()
	{
		valueConverter.Culture.Should().Be(CultureInfo.InvariantCulture);
	}

	[Fact]
	public void WhenConvertedInAGermanCurrentCulture_ThenAPointIsTheDecimalSeparator()
	{
		object value = ConvertInGermanCurrentCulture("price", "1.5");
		value.Should().Be(1.5m);
	}

	[Fact]
	public void WhenConvertedInAGermanCurrentCulture_ThenACommaIsNotTheDecimalSeparator()
	{
		Action action = () => ConvertInGermanCurrentCulture("price", "1,5");
		action.Should().Throw<InvalidParameterValueException>();
	}

	[Fact]
	public void WhenConvertedInAGermanCurrentCulture_ThenAnIsoDateIsRead()
	{
		object value = ConvertInGermanCurrentCulture("date", "2026-01-15");
		value.Should().Be(new DateOnly(2026, 1, 15));
	}

	[Fact]
	public void WhenConvertedInAGermanCurrentCulture_ThenTheElementsOfAListOfNumbersAreReadInTheInvariantCulture()
	{
		object value = ConvertInGermanCurrentCulture("ids", "+1;-2");
		value.Should().BeEquivalentTo(new List<int> { 1, -2 });
	}

	private object ConvertInGermanCurrentCulture(string parameterName, string value)
	{
		ParameterMetadata parameter = new CommandMetadata(typeof(PriceCommand)).EnumerateParameters()
			.Single(x => x.Name == parameterName);

		CultureInfo originalCulture = CultureInfo.CurrentCulture;
		CultureInfo.CurrentCulture = new CultureInfo("de-DE");

		try
		{
			return valueConverter.Convert(parameter, [value]);
		}
		finally
		{
			CultureInfo.CurrentCulture = originalCulture;
		}
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand
	{
		[NamedParameter("price")]
		public decimal Price { get; set; }

		[NamedParameter("date")]
		public DateOnly Date { get; set; }

		[NamedParameter("ids")]
		public List<int> Ids { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}