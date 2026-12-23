using System.Globalization;
using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Conversion;

/// <summary>
/// An exception thrown by a converter makes the value invalid: a usage error that names the parameter.
/// </summary>
public class ValueConverter_HavingThrowingConverter_Tests
{
	private readonly Exception exception;

	public ValueConverter_HavingThrowingConverter_Tests()
	{
		ValueConverter valueConverter = new(new ValueConverterOptions
		{
			Converters = new Dictionary<Type, IValueConverter>
			{
				[typeof(Money)] = new MoneyConverter()
			}
		});

		ParameterMetadata parameter = new CommandMetadata(typeof(PriceCommand)).EnumerateParameters()
			.Single();

		try
		{
			valueConverter.Convert(parameter, ["a lot"]);
		}
		catch (Exception ex)
		{
			exception = ex;
		}
	}

	[Fact]
	public void WhenConverted_ThenInvalidParameterValueExceptionIsThrown()
	{
		exception.Should().BeOfType<InvalidParameterValueException>();
	}

	[Fact]
	public void WhenConverted_ThenTheExceptionHasTheValue()
	{
		exception.As<InvalidParameterValueException>().Value.Should().Be("a lot");
	}

	[Fact]
	public void WhenConverted_ThenTheExceptionKeepsTheExceptionOfTheConverter()
	{
		exception.InnerException.Should().BeOfType<FormatException>();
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

	private class MoneyConverter : IValueConverter
	{
		public object Convert(string value, Type type, CultureInfo culture)
		{
			throw new FormatException("Not an amount of money.");
		}
	}
}