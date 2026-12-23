namespace DustInTheWind.ConsoleTools.Commando;

public partial class EnhancedConsole
{
	public void WriteValue(string name, object value)
	{
		DisplayIndentation(ConsoleOutput.Out);
		DisplayValueInternal(name, value);
	}

	public void WriteError(Exception exception)
	{
		ConsoleOutput.Error.WriteLine(exception.ToString(), ErrorColor);
	}

	public void WriteError(string message)
	{
		DisplayIndentation(ConsoleOutput.Error);
		ConsoleOutput.Error.WriteLine(message, ErrorColor);
	}

	public void WriteWarning(string message)
	{
		DisplayIndentation(ConsoleOutput.Error);
		ConsoleOutput.Error.WriteLine(message, WarningColor);
	}

	public void WriteSuccess(string message)
	{
		DisplayIndentation(ConsoleOutput.Out);
		WriteLineWithColor(SuccessColor, message);
	}

	public void WriteInfo(string message)
	{
		DisplayIndentation(ConsoleOutput.Out);
		WriteLineWithColor(InfoColor, message);
	}

	public void WriteNote(string message)
	{
		DisplayIndentation(ConsoleOutput.Out);
		WriteLineWithColor(NoteColor, message);
	}
}