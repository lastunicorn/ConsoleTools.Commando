using System.Globalization;

namespace DustInTheWind.ConsoleTools.Commando.Commands.Help;

internal class HelpViewModel
{
	public CommandsOverviewInfo CommandsOverviewInfo { get; set; }

	/// <summary>
	/// The commands with the name asked for, in the order of the commands: several when they share the name.
	/// </summary>
	public List<CommandFullInfo> CommandsFullInfo { get; set; }

	/// <summary>
	/// The culture in which the values of the command line are read, or <c>null</c> when it is the invariant one.
	/// </summary>
	public CultureInfo ParsingCulture { get; set; }
}