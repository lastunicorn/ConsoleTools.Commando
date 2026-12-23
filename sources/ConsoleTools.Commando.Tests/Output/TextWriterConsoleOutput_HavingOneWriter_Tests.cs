using DustInTheWind.ConsoleTools.Commando.Output;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Output;

public class TextWriterConsoleOutput_HavingOneWriter_Tests
{
	private readonly StringWriter writer = new();

	public TextWriterConsoleOutput_HavingOneWriter_Tests()
	{
		TextWriterConsoleOutput consoleOutput = new(writer);

		consoleOutput.Out.WriteLine("line 1");
		consoleOutput.Error.WriteLine("error");
		consoleOutput.Out.WriteLine("line 2");
	}

	[Fact]
	public void WhenWritten_ThenBothStreamsGoToTheWriterInTheOrderTheyAreWritten()
	{
		string[] lines = writer.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
		lines.Should().Equal("line 1", "error", "line 2");
	}
}