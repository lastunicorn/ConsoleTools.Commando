namespace DustInTheWind.ConsoleTools.Commando.Parsing;

/// <summary>
/// The options of the <see cref="PosixSyntax"/>.
/// </summary>
public class PosixSyntaxOptions
{
	/// <summary>
	/// Gets the characters that separate the name of an option from its value in the same argument, as in
	/// <c>--name=value</c>. The name ends at the first of them, so the value may contain any of them. By default,
	/// <c>=</c> and <c>:</c>.
	/// </summary>
	public IReadOnlyList<char> ValueSeparators { get; init; } = ['=', ':'];

	/// <summary>
	/// Gets a value that specifies if the names of the commands and of the options are compared without regard to
	/// case. By default <c>false</c>: <c>-v</c> and <c>-V</c> are different options.
	/// </summary>
	public bool IgnoreCase { get; init; }

	/// <summary>
	/// Gets the name of the option that asks for the help of a command: <c>app price --help</c> runs as
	/// <c>app help price</c>. By default <c>help</c>. <c>null</c> turns it off.
	/// </summary>
	public string HelpOptionName { get; init; } = "help";

	/// <summary>
	/// Gets the short name of the option that asks for the help of a command: <c>app price -h</c> runs as
	/// <c>app help price</c>. By default <c>'h'</c>. <c>'\0'</c> turns it off.
	/// </summary>
	public char HelpOptionShortName { get; init; } = 'h';
}