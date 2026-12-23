using System.Globalization;
using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Conversion;

/// <summary>
/// A converter that returns a value of another type than the one it is given is a bug, not a mistake of the user.
/// </summary>
public class ValueConverter_HavingConverterReturningAnotherType_Tests
{
	[Fact]
	public void WhenConverted_ThenInvalidOperationExceptionIsThrown()
	{
		ValueConverter valueConverter = new(new ValueConverterOptions
		{
			Converters = new Dictionary<Type, IValueConverter>
			{
				[typeof(Money)] = new TextConverter()
			}
		});

		ParameterMetadata parameter = new CommandMetadata(typeof(PriceCommand)).EnumerateParameters()
			.Single();

		Action action = () => valueConverter.Convert(parameter, ["1 EUR"]);

		action.Should().Throw<InvalidOperationException>();
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand
	{
		[NamedParameter("price")]
		public Money Price { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	private record Money(decimal Amount);

	private class TextConverter : IValueConverter
	{
		public object Convert(string value, Type type, CultureInfo culture)
		{
			return value;
		}
	}
}