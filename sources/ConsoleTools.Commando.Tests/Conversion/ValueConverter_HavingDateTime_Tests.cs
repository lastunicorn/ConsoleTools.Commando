using System.Globalization;
using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Conversion;

/// <summary>
/// A time given with an offset is converted to UTC, not to the local clock of the machine, so the result is the same
/// on every machine. A time without an offset is kept as typed.
/// </summary>
public class ValueConverter_HavingDateTime_Tests
{
	private readonly ValueConverter valueConverter = new();

	[Theory]
	[InlineData("2026-01-05T10:28:00Z", "2026-01-05T10:28:00")]
	[InlineData("2026-01-05T10:28:00+02:00", "2026-01-05T08:28:00")]
	[InlineData("2026-01-05T10:28:00-05:00", "2026-01-05T15:28:00")]
	[InlineData("2026-01-05 10:28", "2026-01-05T10:28:00")]
	public void WhenConverted_ThenTheTimeIsTheUtcTimeOrTheTimeTyped(string value, string expectedTime)
	{
		DateTime time = (DateTime)Convert("at", value);
		time.Should().Be(DateTime.Parse(expectedTime, CultureInfo.InvariantCulture));
	}

	[Theory]
	[InlineData("2026-01-05T10:28:00Z", DateTimeKind.Utc)]
	[InlineData("2026-01-05T10:28:00+02:00", DateTimeKind.Utc)]
	[InlineData("2026-01-05 10:28", DateTimeKind.Unspecified)]
	public void WhenConverted_ThenTheKindIsUtcOnlyForATimeWithAnOffset(string value, DateTimeKind expectedKind)
	{
		DateTime time = (DateTime)Convert("at", value);
		time.Kind.Should().Be(expectedKind);
	}

	[Fact]
	public void WhenConvertedForANullableDateTime_ThenATimeWithAnOffsetIsConvertedToUtc()
	{
		DateTime? time = (DateTime?)Convert("until", "2026-01-05T10:28:00+02:00");
		time.Should().Be(new DateTime(2026, 1, 5, 8, 28, 0, DateTimeKind.Utc));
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
		[NamedParameter("at")]
		public DateTime At { get; set; }

		[NamedParameter("until", IsMandatory = false)]
		public DateTime? Until { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}