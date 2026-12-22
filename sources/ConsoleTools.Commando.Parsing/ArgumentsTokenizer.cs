using DustInTheWind.ConsoleTools.Commando.Syntax;

namespace DustInTheWind.ConsoleTools.Commando.Parsing;

internal static class ArgumentsTokenizer
{
	private const string EndOfOptions = "--";

	/// <summary>
	/// Makes a token from each argument. An argument that is not an option is a word. The arguments are not
	/// trimmed: the shell has already removed the spaces that were not quoted.
	/// </summary>
	/// <param name="args">The arguments of the command line.</param>
	/// <param name="hasEndOfOptions">Whether <c>--</c> ends the options, making every argument after it a literal.</param>
	/// <param name="createOptionToken">Returns the option token of an argument, or <c>null</c> when it is not an option.</param>
	public static TokenizedCommandLine Tokenize(IReadOnlyList<string> args, bool hasEndOfOptions, Func<string, int, CommandLineToken> createOptionToken)
	{
		if (args == null)
			return new TokenizedCommandLine([], []);

		List<CommandLineToken> tokens = new();
		bool isAfterEndOfOptions = false;

		for (int index = 0; index < args.Count; index++)
		{
			string arg = args[index];

			if (arg == null)
				continue;

			if (isAfterEndOfOptions)
				tokens.Add(new LiteralToken(arg, index));
			else if (hasEndOfOptions && arg == EndOfOptions)
				isAfterEndOfOptions = true;
			else
				tokens.Add(createOptionToken(arg, index) ?? new WordToken(arg, index));
		}

		return new TokenizedCommandLine(args, tokens);
	}
}