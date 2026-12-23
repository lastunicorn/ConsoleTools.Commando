using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Tests.Running;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Output;

/// <summary>
/// The console output writes to the streams of the console as they are when it writes, so that a redirection made
/// after it was created still applies.
/// </summary>
[Collection(nameof(ProcessStateCollection))]
public class SystemConsoleOutput_HavingRedirectedConsole_Tests : IDisposable
{
	private readonly SystemConsoleOutput consoleOutput = new();
	private readonly StringWriter outputWriter = new();
	private readonly StringWriter errorWriter = new();
	private readonly TextWriter originalOutputWriter;
	private readonly TextWriter originalErrorWriter;
	private readonly ConsoleColor colorAfterWriting;

	public SystemConsoleOutput_HavingRedirectedConsole_Tests()
	{
		originalOutputWriter = Console.Out;
		originalErrorWriter = Console.Error;
		Console.SetOut(outputWriter);
		Console.SetError(errorWriter);
		Console.ForegroundColor = ConsoleColor.Cyan;

		consoleOutput.Out.Write("text ");
		consoleOutput.Out.WriteLine("line", ConsoleColor.Green);
		consoleOutput.Error.WriteLine("error", ConsoleColor.Red);

		colorAfterWriting = Console.ForegroundColor;
	}

	public void Dispose()
	{
		Console.SetOut(originalOutputWriter);
		Console.SetError(originalErrorWriter);
		Console.ResetColor();
	}

	[Fact]
	public void WhenWritten_ThenTheOutputGoesToConsoleOut()
	{
		outputWriter.ToString().Should().Be("text line" + Environment.NewLine);
	}

	[Fact]
	public void WhenWritten_ThenTheErrorGoesToConsoleError()
	{
		errorWriter.ToString().Should().Be("error" + Environment.NewLine);
	}

	[Fact]
	public void WhenWrittenInAColor_ThenTheColorOfTheConsoleIsRestored()
	{
		colorAfterWriting.Should().Be(ConsoleColor.Cyan);
	}
}