using DustInTheWind.ConsoleTools.Commando.Syntax;

namespace DustInTheWind.ConsoleTools.Commando.Parsing;

/// <summary>
/// Recognizes the Windows options: <c>/name</c>, with an optional inline value after a separator. The name is
/// compared with both declared names of a parameter: <c>/v</c> is the short name <c>v</c>.
/// </summary>
internal class WindowsTokenRules(char[] valueSeparators)
{
	/// <summary>
	/// Returns the option token written in the argument, or <c>null</c> when the argument is not an option.
	/// A single <c>/</c> is not an option.
	/// </summary>
	public CommandLineToken CreateOptionToken(string arg, int index)
	{
		if (!arg.StartsWith('/'))
			return null;

		(string name, string value) = ValueSeparation.SplitAtFirstSeparator(arg[1..], valueSeparators);

		return name.Length == 0
			? null
			: new OptionToken(arg, index, name, NameForm.Any, value);
	}
}