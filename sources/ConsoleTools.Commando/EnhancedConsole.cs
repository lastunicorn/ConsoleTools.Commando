using DustInTheWind.ConsoleTools.Commando.Output;

namespace DustInTheWind.ConsoleTools.Commando;

/// <summary>
/// Writes text, values and messages, in colors, to an <see cref="IConsoleOutput"/>: the messages of errors and
/// warnings to its standard error, everything else to its standard output. It is the base class of
/// <see cref="ViewBase{TViewModel}"/>.
/// </summary>
public partial class EnhancedConsole
{
	private IConsoleOutput consoleOutput;

	/// <summary>
	/// Initializes a new instance of the <see cref="EnhancedConsole"/> class that writes to the console of the
	/// process, until <see cref="ConsoleOutput"/> is set.
	/// </summary>
	public EnhancedConsole()
		: this(new SystemConsoleOutput())
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="EnhancedConsole"/> class that writes to the specified output.
	/// </summary>
	public EnhancedConsole(IConsoleOutput consoleOutput)
	{
		ConsoleOutput = consoleOutput;
	}

	/// <summary>
	/// The output to which it writes. Before a view displays its view model, Commando sets it to the output of the
	/// application, the one chosen with <c>UseConsoleOutput</c>.
	/// </summary>
	public IConsoleOutput ConsoleOutput
	{
		get => consoleOutput;
		set => consoleOutput = value ?? throw new ArgumentNullException(nameof(value));
	}

	public void WriteLine()
	{
		ConsoleOutput.Out.WriteLine();
	}

	public void WriteHorizontalLine(int margin = 0)
	{
		for (int i = 0; i < margin; i++)
			ConsoleOutput.Out.WriteLine();

		ConsoleOutput.Out.WriteLine(new string('-', 79));

		for (int i = 0; i < margin; i++)
			ConsoleOutput.Out.WriteLine();
	}

	public void WriteHorizontalLine(int topMargin, int bottomMargin)
	{
		for (int i = 0; i < topMargin; i++)
			ConsoleOutput.Out.WriteLine();

		ConsoleOutput.Out.WriteLine(new string('-', 79));

		for (int i = 0; i < bottomMargin; i++)
			ConsoleOutput.Out.WriteLine();
	}

	private void WriteWithColor(ConsoleColor color, string text)
	{
		ConsoleOutput.Out.Write(text, color);
	}

	private void WriteLineWithColor(ConsoleColor color, string text)
	{
		ConsoleOutput.Out.WriteLine(text, color);
	}
}