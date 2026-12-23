using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Conversion;

/// <summary>
/// A collection of any element type takes the elements of all its values, each one converted like a single value,
/// and is built as an array, a list or a set, as the type of the property asks.
/// </summary>
public class ValueConverter_HavingCollectionOfAnyType_Tests
{
	private readonly ValueConverter valueConverter = new();

	[Fact]
	public void WhenConvertedForAnArray_ThenTheArrayHasTheElementsOfAllTheValues()
	{
		object value = Convert("names", "a,b", "c");
		value.Should().BeOfType<string[]>()
			.Which.Should().Equal("a", "b", "c");
	}

	[Fact]
	public void WhenConvertedForAReadOnlyList_ThenAListIsCreated()
	{
		object value = Convert("codes", "a;b");
		value.Should().BeOfType<List<string>>()
			.Which.Should().Equal("a", "b");
	}

	[Fact]
	public void WhenConvertedForAnEnumerable_ThenAListIsCreated()
	{
		object value = Convert("tags", "a,b");
		value.Should().BeOfType<List<string>>()
			.Which.Should().Equal("a", "b");
	}

	[Fact]
	public void WhenConvertedForAListOfDecimals_ThenTheElementsAreNumbers()
	{
		object value = Convert("prices", "1.5;2");
		value.Should().BeOfType<List<decimal>>()
			.Which.Should().Equal(1.5m, 2m);
	}

	[Fact]
	public void WhenConvertedForAnArrayOfDates_ThenTheElementsAreDates()
	{
		object value = Convert("days", "2026-01-15,2026-01-16");
		value.Should().BeOfType<DateOnly[]>()
			.Which.Should().Equal(new DateOnly(2026, 1, 15), new DateOnly(2026, 1, 16));
	}

	[Fact]
	public void WhenConvertedForAnArrayOfTimes_ThenATimeWithAnOffsetIsConvertedToUtc()
	{
		object value = Convert("times", "2026-01-05T10:28:00+02:00");
		value.Should().BeOfType<DateTime[]>()
			.Which.Should().Equal(new DateTime(2026, 1, 5, 8, 28, 0, DateTimeKind.Utc));
	}

	[Fact]
	public void WhenConvertedForAListOfAnEnum_ThenTheElementsAreValuesOfTheEnum()
	{
		object value = Convert("sides", "Long,Short");
		value.Should().BeOfType<List<Side>>()
			.Which.Should().Equal(Side.Long, Side.Short);
	}

	[Fact]
	public void WhenConvertedForASet_ThenASetIsCreatedWithoutTheRepeatedElements()
	{
		object value = Convert("ids", "1,2", "2,3");
		value.Should().BeOfType<HashSet<int>>()
			.Which.Should().BeEquivalentTo([1, 2, 3]);
	}

	[Fact]
	public void WhenConvertedForAListOfANullableType_ThenTheElementsAreConverted()
	{
		object value = Convert("limits", "1,2");
		value.Should().BeOfType<List<int?>>()
			.Which.Should().Equal(1, 2);
	}

	private object Convert(string parameterName, params string[] values)
	{
		ParameterMetadata parameter = new CommandMetadata(typeof(ListCommand)).EnumerateParameters()
			.Single(x => x.Name == parameterName);

		return valueConverter.Convert(parameter, values);
	}

	[NamedCommand("list")]
	private class ListCommand : IConsoleCommand
	{
		[NamedParameter("names", IsMandatory = false)]
		public string[] Names { get; set; }

		[NamedParameter("codes", IsMandatory = false)]
		public IReadOnlyList<string> Codes { get; set; }

		[NamedParameter("tags", IsMandatory = false)]
		public IEnumerable<string> Tags { get; set; }

		[NamedParameter("prices", IsMandatory = false)]
		public List<decimal> Prices { get; set; }

		[NamedParameter("days", IsMandatory = false)]
		public DateOnly[] Days { get; set; }

		[NamedParameter("times", IsMandatory = false)]
		public DateTime[] Times { get; set; }

		[NamedParameter("sides", IsMandatory = false)]
		public List<Side> Sides { get; set; }

		[NamedParameter("ids", IsMandatory = false)]
		public ISet<int> Ids { get; set; }

		[NamedParameter("limits", IsMandatory = false)]
		public ICollection<int?> Limits { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	private enum Side
	{
		Long,
		Short
	}
}