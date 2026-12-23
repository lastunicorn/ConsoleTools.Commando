using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Conversion;

/// <summary>
/// An element of a collection that cannot be converted is an invalid value, which names that element.
/// </summary>
public class ValueConverter_HavingInvalidElement_Tests
{
	private readonly Exception exception;

	public ValueConverter_HavingInvalidElement_Tests()
	{
		ParameterMetadata parameter = new CommandMetadata(typeof(ListCommand)).EnumerateParameters()
			.Single();

		ValueConverter valueConverter = new();

		try
		{
			valueConverter.Convert(parameter, ["1,x"]);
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
	public void WhenConverted_ThenTheExceptionHasTheInvalidElement()
	{
		exception.As<InvalidParameterValueException>().Value.Should().Be("x");
	}

	[Fact]
	public void WhenConverted_ThenTheExceptionNamesTheParameter()
	{
		exception.As<InvalidParameterValueException>().ParameterName.Should().Be("ids");
	}

	[NamedCommand("list")]
	private class ListCommand : IConsoleCommand
	{
		[NamedParameter("ids")]
		public List<int> Ids { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}