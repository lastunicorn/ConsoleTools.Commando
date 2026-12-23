using DustInTheWind.ConsoleTools.Commando.Output;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Output;

/// <summary>
/// An indented message is indented on the stream it is written to: stdout for the information, stderr for the
/// errors and the warnings.
/// </summary>
public class EnhancedConsole_HavingIndentation_Tests
{
	private readonly StringWriter outputWriter = new();
	private readonly StringWriter errorWriter = new();

	public EnhancedConsole_HavingIndentation_Tests()
	{
		EnhancedConsole enhancedConsole = new(new TextWriterConsoleOutput(outputWriter, errorWriter));

		enhancedConsole.WithIndentation("Prices:", () =>
		{
			enhancedConsole.WriteValue("EUR", 3);
			enhancedConsole.WriteWarning("USD is old.");
			enhancedConsole.WriteError("RON failed.");
		});
	}

	[Fact]
	public void WhenWritten_ThenTheInformationIsIndentedOnStdout()
	{
		string[] lines = outputWriter.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
		lines.Should().Equal("Prices:", "    EUR: 3");
	}

	[Fact]
	public void WhenWritten_ThenTheWarningsAndTheErrorsAreIndentedOnStderr()
	{
		string[] lines = errorWriter.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
		lines.Should().Equal("    USD is old.", "    RON failed.");
	}
}