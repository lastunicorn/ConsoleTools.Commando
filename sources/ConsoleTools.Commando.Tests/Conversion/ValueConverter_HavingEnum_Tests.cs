using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Conversion;

/// <summary>
/// An enum takes only the names of its values, case ignored, as the help lists them. A number, which may be no value
/// of the enum, and names separated by commas, which would be combined as flags, are invalid values.
/// </summary>
public class ValueConverter_HavingEnum_Tests
{
	private readonly ValueConverter valueConverter = new();

	[Theory]
	[InlineData("Session", Grouping.Session)]
	[InlineData("session", Grouping.Session)]
	[InlineData("DATE", Grouping.Date)]
	public void WhenConverted_ThenTheNameIsConvertedCaseIgnored(string value, Grouping expectedValue)
	{
		object result = Convert("group-by", value);
		result.Should().Be(expectedValue);
	}

	[Theory]
	[InlineData("hour")]
	[InlineData("5")]
	[InlineData("1")]
	[InlineData("-1")]
	[InlineData("session,date")]
	[InlineData("session|date")]
	[InlineData("")]
	public void WhenConverted_ThenAnythingElseThanANameIsAnInvalidValue(string value)
	{
		Action action = () => Convert("group-by", value);

		action.Should().Throw<InvalidParameterValueException>()
			.Which.Value.Should().Be(value);
	}

	[Fact]
	public void WhenConvertedForANullableEnum_ThenTheNameIsConverted()
	{
		object result = Convert("then-by", "date");
		result.Should().Be(Grouping.Date);
	}

	[Fact]
	public void WhenConvertedForANullableEnum_ThenAnEmptyValueIsNull()
	{
		object result = Convert("then-by", "");
		result.Should().BeNull();
	}

	[Fact]
	public void WhenConvertedForANullableEnum_ThenANumberIsAnInvalidValue()
	{
		Action action = () => Convert("then-by", "5");
		action.Should().Throw<InvalidParameterValueException>();
	}

	[Fact]
	public void WhenConvertedForAListOfTheEnum_ThenEachNameIsAnElement()
	{
		object result = Convert("groups", "session,date");
		result.Should().BeOfType<List<Grouping>>()
			.Which.Should().Equal(Grouping.Session, Grouping.Date);
	}

	[Fact]
	public void WhenConvertedForAListOfTheEnum_ThenANumberIsAnInvalidElement()
	{
		Action action = () => Convert("groups", "session,1");

		action.Should().Throw<InvalidParameterValueException>()
			.Which.Value.Should().Be("1");
	}

	[Theory]
	[InlineData("Up", Direction.Up)]
	[InlineData("UP", Direction.UP)]
	public void WhenConvertedForAnEnumWithNamesDifferingByCase_ThenTheNameAsDeclaredIsConverted(string value, Direction expectedValue)
	{
		object result = Convert("direction", value);
		result.Should().Be(expectedValue);
	}

	[Fact]
	public void WhenConvertedForAnEnumWithNamesDifferingByCase_ThenANameMatchingSeveralIsAnInvalidValue()
	{
		Action action = () => Convert("direction", "up");
		action.Should().Throw<InvalidParameterValueException>();
	}

	private object Convert(string parameterName, string value)
	{
		ParameterMetadata parameter = new CommandMetadata(typeof(SessionsCommand)).EnumerateParameters()
			.Single(x => x.Name == parameterName);

		return valueConverter.Convert(parameter, [value]);
	}

	[NamedCommand("sessions")]
	private class SessionsCommand : IConsoleCommand
	{
		[NamedParameter("group-by")]
		public Grouping GroupBy { get; set; }

		[NamedParameter("then-by", IsMandatory = false)]
		public Grouping? ThenBy { get; set; }

		[NamedParameter("groups", IsMandatory = false)]
		public List<Grouping> Groups { get; set; }

		[NamedParameter("direction", IsMandatory = false)]
		public Direction Direction { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	public enum Grouping
	{
		Session,
		Date
	}

	public enum Direction
	{
		Up,
		UP
	}
}