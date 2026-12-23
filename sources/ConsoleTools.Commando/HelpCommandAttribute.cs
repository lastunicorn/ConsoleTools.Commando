namespace DustInTheWind.ConsoleTools.Commando;

/// <summary>
/// Marks the help command: the one that runs for an empty command line, for the help option, like <c>--help</c>,
/// and that the usage errors point to. A class of the application marked with it replaces the built-in help
/// command. Only one class can be marked with it, besides the built-in one.
/// </summary>
public class HelpCommandAttribute : NamedCommandAttribute
{
	public HelpCommandAttribute(string name)
		: base(name)
	{
	}
}