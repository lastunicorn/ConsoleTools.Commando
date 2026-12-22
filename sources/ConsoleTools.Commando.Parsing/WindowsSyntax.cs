using DustInTheWind.ConsoleTools.Commando.Syntax;

namespace DustInTheWind.ConsoleTools.Commando.Parsing;

/// <summary>
/// The Windows command line syntax, used by the tools that come with Windows.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item><c>/name</c> is an option, compared with the name of a parameter, or else with its short name: <c>/v</c>.</item>
/// <item>An inline value follows a separator: <c>/name:value</c>, <c>/name=value</c>.</item>
/// <item>The names are compared without regard to case, unless <see cref="WindowsSyntaxOptions.IgnoreCase"/> is off.</item>
/// <item>Any other argument is a word, including one that starts with <c>-</c>, unless
/// <see cref="WindowsSyntaxOptions.AcceptPosixForms"/> is on.</item>
/// </list>
/// Every argument that starts with <c>/</c> is an option, so this syntax does not suit an application that takes
/// Unix paths.
/// </remarks>
public class WindowsSyntax : ICliSyntax
{
	private readonly WindowsTokenRules tokenRules;
	private readonly PosixTokenRules posixTokenRules;

	/// <summary>
	/// Gets the comparer of the names typed on the command line with the declared ones. It ignores the case, unless
	/// <see cref="WindowsSyntaxOptions.IgnoreCase"/> is off.
	/// </summary>
	public StringComparer NameComparer { get; }

	/// <summary>
	/// Gets the name of the option that asks for the help of a command, from
	/// <see cref="WindowsSyntaxOptions.HelpOptionName"/>.
	/// </summary>
	public string HelpOptionName { get; }

	/// <summary>
	/// Gets the short name of the option that asks for the help of a command, from
	/// <see cref="WindowsSyntaxOptions.HelpOptionShortName"/>.
	/// </summary>
	public char HelpOptionShortName { get; }

	/// <summary>
	/// Initializes a new instance of the <see cref="WindowsSyntax"/> class, with the default options.
	/// </summary>
	public WindowsSyntax()
		: this(new WindowsSyntaxOptions())
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="WindowsSyntax"/> class, with the specified options.
	/// </summary>
	public WindowsSyntax(WindowsSyntaxOptions options)
	{
		if (options == null)
			throw new ArgumentNullException(nameof(options));

		char[] valueSeparators = options.ValueSeparators?.ToArray() ?? [];
		tokenRules = new WindowsTokenRules(valueSeparators);

		if (options.AcceptPosixForms)
			posixTokenRules = new PosixTokenRules(valueSeparators);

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
		bool hasEndOfOptions = posixTokenRules != null;
		return ArgumentsTokenizer.Tokenize(args, hasEndOfOptions, CreateOptionToken);
	}

	private CommandLineToken CreateOptionToken(string arg, int index)
	{
		return tokenRules.CreateOptionToken(arg, index)
			?? posixTokenRules?.CreateOptionToken(arg, index);
	}

	/// <summary>
	/// Writes the name of a parameter as the user types it: <c>/value</c>.
	/// </summary>
	public string FormatName(string name)
	{
		return "/" + name;
	}

	/// <summary>
	/// Writes the short name of a parameter as the user types it: <c>/v</c>.
	/// </summary>
	public string FormatShortName(char shortName)
	{
		if (shortName == 0)
			return null;

		return "/" + shortName;
	}
}