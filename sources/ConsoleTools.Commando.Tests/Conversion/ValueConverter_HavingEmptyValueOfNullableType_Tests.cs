using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Conversion;

/// <summary>
/// An empty value, as in <c>--count=</c>, is <c>null</c> for a nullable type, and an invalid value for any other.
/// </summary>
public class ValueConverter_HavingEmptyValueOfNullableType_Tests
{
	private readonly ValueConverter valueConverter = new();

	[Theory]
	[InlineData("count")]
	[InlineData("until")]
	public void WhenConvertedForANullableType_ThenTheValueIsNull(string parameterName)
	{
		object value = Convert(parameterName, "");
		value.Should().BeNull();
	}

	[Fact]
	public void WhenConvertedForAValueType_ThenInvalidParameterValueExceptionIsThrown()
	{
		Action action = () => Convert("limit", "");
		action.Should().Throw<InvalidParameterValueException>();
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
		[NamedParameter("count", IsMandatory = false)]
		public int? Count { get; set; }

		[NamedParameter("until", IsMandatory = false)]
		public DateTime? Until { get; set; }

		[NamedParameter("limit", IsMandatory = false)]
		public int Limit { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}