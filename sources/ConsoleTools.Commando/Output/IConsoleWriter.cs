namespace DustInTheWind.ConsoleTools.Commando.Output;

/// <summary>
/// A stream of an <see cref="IConsoleOutput"/>, which writes text in a color when it can.
/// </summary>
public interface IConsoleWriter
{
	/// <summary>
	/// Writes the specified text.
	/// </summary>
	/// <param name="text">The text to write.</param>
	/// <param name="color">The color of the text, or <c>null</c> for the current color.</param>
	void Write(string text, ConsoleColor? color = null);

	/// <summary>
	/// Writes the specified text, followed by a line terminator.
	/// </summary>
	/// <param name="text">The text to write, or <c>null</c> to write only the line terminator.</param>
	/// <param name="color">The color of the text, or <c>null</c> for the current color.</param>
	void WriteLine(string text = null, ConsoleColor? color = null);
}