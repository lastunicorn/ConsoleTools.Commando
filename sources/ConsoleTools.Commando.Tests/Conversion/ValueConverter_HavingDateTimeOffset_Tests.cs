using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Conversion;

/// <summary>
/// A time given without an offset is taken as UTC, not with the offset of the machine, so it is the same instant on
/// every machine. A time given with an offset keeps it.
/// </summary>
public class ValueConverter_HavingDateTimeOffset_Tests
{
	private readonly ValueConverter valueConverter = new();

	[Fact]
	public void WhenConvertedWithoutOffset_ThenTheOffsetIsZero()
	{
		DateTimeOffset time = Convert("2026-01-05 10:28");
		time.Should().Be(new DateTimeOffset(2026, 1, 5, 10, 28, 0, TimeSpan.Zero));
	}

	[Fact]
	public void WhenConvertedWithOffset_ThenTheOffsetIsKept()
	{
		DateTimeOffset time = Convert("2026-01-05T10:28:00+02:00");
		time.Offset.Should().Be(TimeSpan.FromHours(2));
	}

	[Fact]
	public void WhenConvertedWithOffset_ThenTheTimeIsKept()
	{
		DateTimeOffset time = Convert("2026-01-05T10:28:00+02:00");
		time.DateTime.Should().Be(new DateTime(2026, 1, 5, 10, 28, 0));
	}

	private DateTimeOffset Convert(string value)
	{
		ParameterMetadata parameter = new CommandMetadata(typeof(BarsCommand)).EnumerateParameters()
			.Single();

		return (DateTimeOffset)valueConverter.Convert(parameter, [value]);
	}

	[NamedCommand("bars")]
	private class BarsCommand : IConsoleCommand
	{
		[NamedParameter("at")]
		public DateTimeOffset At { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}