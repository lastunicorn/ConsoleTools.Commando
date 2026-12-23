using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Conversion;

/// <summary>
/// A text is a collection of characters, but it is a single value: it is not split.
/// </summary>
public class ValueConverter_HavingTextParameter_Tests
{
	[Fact]
	public void WhenConverted_ThenTheTextIsNotSplit()
	{
		ParameterMetadata parameter = new CommandMetadata(typeof(NoteCommand)).EnumerateParameters()
			.Single();

		ValueConverter valueConverter = new();
		object value = valueConverter.Convert(parameter, ["a,b;c"]);

		value.Should().Be("a,b;c");
	}

	[Fact]
	public void WhenInspected_ThenTheTextIsNotAList()
	{
		ParameterMetadata parameter = new CommandMetadata(typeof(NoteCommand)).EnumerateParameters()
			.Single();

		parameter.IsList.Should().BeFalse();
	}

	[NamedCommand("note")]
	private class NoteCommand : IConsoleCommand
	{
		[NamedParameter("text")]
		public string Text { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}