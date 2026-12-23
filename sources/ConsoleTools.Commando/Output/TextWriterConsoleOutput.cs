namespace DustInTheWind.ConsoleTools.Commando.Output;

/// <summary>
/// An output that writes to text writers, without colors, to capture what an application writes, as in its tests:
/// <c>new TextWriterConsoleOutput(new StringWriter(), new StringWriter())</c>.
/// </summary>
/// <param name="outWriter">Receives the standard output.</param>
/// <param name="errorWriter">Receives the standard error.</param>
public class TextWriterConsoleOutput(TextWriter outWriter, TextWriter errorWriter) : IConsoleOutput
{
	/// <summary>
	/// Initializes a new instance of the <see cref="TextWriterConsoleOutput"/> class that writes both streams to the
	/// same writer, in the order in which they are written, as a terminal shows them.
	/// </summary>
	/// <param name="writer">Receives the standard output and the standard error.</param>
	public TextWriterConsoleOutput(TextWriter writer)
		: this(writer, writer)
	{
	}

	/// <summary>
	/// Writes to the writer of the standard output.
	/// </summary>
	public IConsoleWriter Out { get; } = new TextWriterConsoleWriter(outWriter);

	/// <summary>
	/// Writes to the writer of the standard error.
	/// </summary>
	public IConsoleWriter Error { get; } = new TextWriterConsoleWriter(errorWriter);
}