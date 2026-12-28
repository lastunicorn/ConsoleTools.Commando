using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Conversion;

/// <summary>
/// A <c>[Flags]</c> enum takes the names of its values separated by <c>|</c>, as the help writes them, and combines
/// them. A number and names separated by commas are still invalid values.
/// </summary>
public class ValueConverter_HavingFlagsEnum_Tests
{
	private readonly ValueConverter valueConverter = new();

	[Theory]
	[InlineData("read", Access.Read)]
	[InlineData("None", Access.None)]
	[InlineData("read|write", Access.Read | Access.Write)]
	[InlineData("Read | Execute", Access.Read | Access.Execute)]
	[InlineData("read|write|execute", Access.Read | Access.Write | Access.Execute)]
	[InlineData("read|read", Access.Read)]
	public void WhenConverted_ThenTheNamesAreCombined(string value, Access expectedValue)
	{
		object result = Convert("access", value);
		result.Should().Be(expectedValue);
	}

	[Theory]
	[InlineData("3")]
	[InlineData("read,write")]
	[InlineData("read|")]
	[InlineData("read|delete")]
	[InlineData("read|2")]
	public void WhenConverted_ThenAnythingElseThanNamesIsAnInvalidValue(string value)
	{
		Action action = () => Convert("access", value);

		action.Should().Throw<InvalidParameterValueException>()
			.Which.Value.Should().Be(value);
	}

	[Fact]
	public void WhenConvertedForAListOfTheEnum_ThenEachElementCombinesItsNames()
	{
		object result = Convert("accesses", "read|write,execute");
		result.Should().BeOfType<List<Access>>()
			.Which.Should().Equal(Access.Read | Access.Write, Access.Execute);
	}

	private object Convert(string parameterName, string value)
	{
		ParameterMetadata parameter = new CommandMetadata(typeof(ShareCommand)).EnumerateParameters()
			.Single(x => x.Name == parameterName);

		return valueConverter.Convert(parameter, [value]);
	}

	[NamedCommand("share")]
	private class ShareCommand : IConsoleCommand
	{
		[NamedParameter("access")]
		public Access Access { get; set; }

		[NamedParameter("accesses", IsMandatory = false)]
		public List<Access> Accesses { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	[Flags]
	public enum Access
	{
		None = 0,
		Read = 1,
		Write = 2,
		Execute = 4
	}
}