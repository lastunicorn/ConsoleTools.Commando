using DustInTheWind.ConsoleTools.Commando.Output;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Output;

public class TextWriterConsoleOutput_HavingTwoWriters_Tests
{
	private readonly StringWriter outputWriter = new();
	private readonly StringWriter errorWriter = new();

	public TextWriterConsoleOutput_HavingTwoWriters_Tests()
	{
		TextWriterConsoleOutput consoleOutput = new(outputWriter, errorWriter);

		consoleOutput.Out.Write("text ");
		consoleOutput.Error.WriteLine("error", ConsoleColor.Red);
		consoleOutput.Out.WriteLine("line", ConsoleColor.Green);
		consoleOutput.Out.WriteLine();
	}

	[Fact]
	public void WhenWritten_ThenTheOutputGoesToItsWriterWithoutColors()
	{
		outputWriter.ToString().Should().Be("text line" + Environment.NewLine + Environment.NewLine);
	}

	[Fact]
	public void WhenWritten_ThenTheErrorGoesToItsWriterWithoutColors()
	{
		errorWriter.ToString().Should().Be("error" + Environment.NewLine);
	}
}