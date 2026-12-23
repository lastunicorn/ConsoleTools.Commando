using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Controls.Tables;

namespace DustInTheWind.ConsoleTools.Commando.Commands.Help;

/// <summary>
/// Renders a <see cref="DataGrid"/> through an <see cref="IConsoleWriter"/>, in the foreground colors of its parts.
/// The writer has no background colors, and the help sets none.
/// </summary>
internal class ConsoleWriterTablePrinter(IConsoleWriter writer) : ITablePrinter
{
	private readonly IConsoleWriter writer = writer ?? throw new ArgumentNullException(nameof(writer));

	public void Write(char c, ConsoleColor? foregroundColor = null, ConsoleColor? backgroundColor = null)
	{
		writer.Write(c.ToString(), foregroundColor);
	}

	public void Write(string text, ConsoleColor? foregroundColor = null, ConsoleColor? backgroundColor = null)
	{
		writer.Write(text, foregroundColor);
	}

	public void WriteLine(string text, ConsoleColor? foregroundColor = null, ConsoleColor? backgroundColor = null)
	{
		writer.WriteLine(text, foregroundColor);
	}

	public void WriteLine()
	{
		writer.WriteLine();
	}

	public void Flush()
	{
	}
}