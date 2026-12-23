namespace DustInTheWind.ConsoleTools.Commando.Output;

/// <summary>
/// Writes to a stream of the console of the process, in a color set through <see cref="Console.ForegroundColor"/>
/// and restored after the text.
/// </summary>
/// <param name="getWriter">Returns the stream, at each write.</param>
internal class SystemConsoleWriter(Func<TextWriter> getWriter) : IConsoleWriter
{
	private readonly Func<TextWriter> getWriter = getWriter ?? throw new ArgumentNullException(nameof(getWriter));

	public void Write(string text, ConsoleColor? color = null)
	{
		WriteInColor(color, x => x.Write(text));
	}

	private void WriteInColor(ConsoleColor? color, Action<TextWriter> write)
	{
		TextWriter writer = getWriter();

		if (color == null)
		{
			write(writer);
			return;
		}

		ConsoleColor initialColor = Console.ForegroundColor;
		Console.ForegroundColor = color.Value;

		try
		{
			write(writer);
		}
		finally
		{
			Console.ForegroundColor = initialColor;
		}
	}

	public void WriteLine(string text = null, ConsoleColor? color = null)
	{
		WriteInColor(color, x => x.WriteLine(text));
	}
}