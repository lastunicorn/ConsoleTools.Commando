namespace DustInTheWind.ConsoleTools.Commando.Syntax;

/// <summary>
/// A command line syntax: how the options, their values and the operands are written. It splits the command line
/// into tokens, and it writes and compares names the way the user types them.
/// </summary>
/// <remarks>
/// A syntax knows nothing about the commands. Deciding which word is the command name, and which token is the
/// value of an option, needs the parameters of the commands, so the core does it, the same way for every syntax.
/// </remarks>
public interface ICliSyntax
{
	/// <summary>
	/// Gets the comparer of the names typed on the command line, of commands and of options, with the declared ones.
	/// </summary>
	StringComparer NameComparer { get; }

	/// <summary>
	/// Gets the name of the option that asks for the help of a command, like <c>help</c> for <c>--help</c>, or
	/// <c>null</c> when the syntax has none. A command that declares a parameter with this name keeps it.
	/// </summary>
	string HelpOptionName => null;

	/// <summary>
	/// Gets the short name of the option that asks for the help of a command, like <c>'h'</c> for <c>-h</c>, or
	/// <c>'\0'</c> when the syntax has none. A command that declares a parameter with this short name keeps it.
	/// </summary>
	char HelpOptionShortName => '\0';

	/// <summary>
	/// Splits the arguments of the command line into tokens.
	/// </summary>
	/// <param name="args">The arguments of the command line, as received by <c>Main</c>.</param>
	TokenizedCommandLine Tokenize(IReadOnlyList<string> args);

	/// <summary>
	/// Writes the name of a parameter as the user types it, like <c>--value</c> or <c>/value</c>.
	/// </summary>
	string FormatName(string name);

	/// <summary>
	/// Writes the short name of a parameter as the user types it, like <c>-v</c> or <c>/v</c>.
	/// Returns <c>null</c> when <paramref name="shortName"/> is <c>'\0'</c>, which means that the parameter has no
	/// short name.
	/// </summary>
	string FormatShortName(char shortName);
}