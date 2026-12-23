namespace DustInTheWind.ConsoleTools.Commando.Output;

/// <summary>
/// Writes to a text writer, ignoring the colors.
/// </summary>
internal class TextWriterConsoleWriter(TextWriter writer) : IConsoleWriter
{
	private readonly TextWriter writer = writer ?? throw new ArgumentNullException(nameof(writer));

	public void Write(string text, ConsoleColor? color = null)
	{
		writer.Write(text);
	}

	public void WriteLine(string text = null, ConsoleColor? color = null)
	{
		writer.WriteLine(text);
	}
}