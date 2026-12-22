namespace DustInTheWind.ConsoleTools.Commando.Parsing;

/// <summary>
/// The options of the <see cref="WindowsSyntax"/>.
/// </summary>
public class WindowsSyntaxOptions
{
	/// <summary>
	/// Gets the characters that separate the name of an option from its value in the same argument, as in
	/// <c>/name:value</c>. The name ends at the first of them, so the value may contain any of them, as in
	/// <c>/path:C:\data</c>. By default, <c>:</c> and <c>=</c>.
	/// </summary>
	public IReadOnlyList<char> ValueSeparators { get; init; } = [':', '='];

	/// <summary>
	/// Gets a value that specifies if the names of the commands and of the options are compared without regard to
	/// case. By default <c>true</c>: <c>/HELP</c> is <c>/help</c>.
	/// </summary>
	public bool IgnoreCase { get; init; } = true;

	/// <summary>
	/// Gets a value that specifies if the POSIX forms are accepted too: <c>--name</c>, <c>-n</c>, <c>-abc</c>, and
	/// <c>--</c> to end the options. By default <c>false</c>.
	/// </summary>
	public bool AcceptPosixForms { get; init; }

	/// <summary>
	/// Gets the name of the option that asks for the help of a command: <c>app price /?</c> runs as
	/// <c>app help price</c>. By default <c>?</c>. <c>null</c> turns it off.
	/// </summary>
	public string HelpOptionName { get; init; } = "?";

	/// <summary>
	/// Gets the short name of the option that asks for the help of a command. By default <c>'\0'</c>: there is none.
	/// </summary>
	public char HelpOptionShortName { get; init; }
}