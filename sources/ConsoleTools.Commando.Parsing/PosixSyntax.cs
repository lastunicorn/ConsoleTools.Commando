using DustInTheWind.ConsoleTools.Commando.Syntax;

namespace DustInTheWind.ConsoleTools.Commando.Parsing;

/// <summary>
/// The POSIX command line syntax, used by most Linux and macOS tools, and the default one.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item><c>--name</c> is an option, compared with the name of a parameter.</item>
/// <item><c>-n</c> is an option, compared with the short name of a parameter.</item>
/// <item><c>-abc</c> is several short options. A letter that takes a value takes the rest: <c>-n5</c>.</item>
/// <item>An inline value follows a separator: <c>--name=value</c>, <c>-n=value</c>.</item>
/// <item><c>--</c> ends the options: every argument after it is an operand.</item>
/// <item>Any other argument is a word, including one that starts with <c>/</c>, like an absolute path.</item>
/// </list>
/// </remarks>
public class PosixSyntax : ICliSyntax
{
	private readonly PosixTokenRules tokenRules;

	/// <summary>
	/// Gets the comparer of the names typed on the command line with the declared ones. It is case-sensitive,
	/// unless <see cref="PosixSyntaxOptions.IgnoreCase"/> is set.
	/// </summary>
	public StringComparer NameComparer { get; }

	/// <summary>
	/// Gets the name of the option that asks for the help of a command, from
	/// <see cref="PosixSyntaxOptions.HelpOptionName"/>.
	/// </summary>
	public string HelpOptionName { get; }

	/// <summary>
	/// Gets the short name of the option that asks for the help of a command, from
	/// <see cref="PosixSyntaxOptions.HelpOptionShortName"/>.
	/// </summary>
	public char HelpOptionShortName { get; }

	/// <summary>
	/// Initializes a new instance of the <see cref="PosixSyntax"/> class, with the default options.
	/// </summary>
	public PosixSyntax()
		: this(new PosixSyntaxOptions())
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="PosixSyntax"/> class, with the specified options.
	/// </summary>
	public PosixSyntax(PosixSyntaxOptions options)
	{
		if (options == null)
			throw new ArgumentNullException(nameof(options));

		char[] valueSeparators = options.ValueSeparators?.ToArray() ?? [];
		tokenRules = new PosixTokenRules(valueSeparators);

		NameComparer = options.IgnoreCase
			? StringComparer.OrdinalIgnoreCase
			: StringComparer.Ordinal;

		HelpOptionName = options.HelpOptionName;
		HelpOptionShortName = options.HelpOptionShortName;
	}

	/// <summary>
	/// Splits the arguments of the command line into tokens.
	/// </summary>
	public TokenizedCommandLine Tokenize(IReadOnlyList<string> args)
	{
		return ArgumentsTokenizer.Tokenize(args, true, tokenRules.CreateOptionToken);
	}

	/// <summary>
	/// Writes the name of a parameter as the user types it: <c>--value</c>.
	/// </summary>
	public string FormatName(string name)
	{
		return "--" + name;
	}

	/// <summary>
	/// Writes the short name of a parameter as the user types it: <c>-v</c>.
	/// </summary>
	public string FormatShortName(char shortName)
	{
		if (shortName == 0)
			return null;

		return "-" + shortName;
	}
}