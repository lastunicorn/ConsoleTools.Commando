using DustInTheWind.ConsoleTools.Commando.Syntax;

namespace DustInTheWind.ConsoleTools.Commando.Parsing;

/// <summary>
/// Recognizes the POSIX options: <c>--name</c>, <c>-n</c> and several short options together, like <c>-abc</c>,
/// each with an optional inline value after a separator.
/// </summary>
internal class PosixTokenRules(char[] valueSeparators)
{
	/// <summary>
	/// Returns the option token written in the argument, or <c>null</c> when the argument is not an option.
	/// </summary>
	public CommandLineToken CreateOptionToken(string arg, int index)
	{
		if (arg.StartsWith("--"))
			return CreateLongOptionToken(arg, index);

		if (arg.StartsWith('-'))
			return CreateShortOptionToken(arg, index);

		return null;
	}

	private OptionToken CreateLongOptionToken(string arg, int index)
	{
		(string name, string value) = ValueSeparation.SplitAtFirstSeparator(arg[2..], valueSeparators);

		return name.Length == 0
			? null
			: new OptionToken(arg, index, name, NameForm.Long, value);
	}

	/// <summary>
	/// A single <c>-</c> is not an option: it usually stands for the standard input or output.
	/// </summary>
	private CommandLineToken CreateShortOptionToken(string arg, int index)
	{
		(string letters, string value) = ValueSeparation.SplitAtFirstSeparator(arg[1..], valueSeparators);

		switch (letters.Length)
		{
			case 0:
				return null;

			case 1:
				return new OptionToken(arg, index, letters, NameForm.Short, value);

			default:
				return new ShortOptionsToken(arg, index, letters, value);
		}
	}
}