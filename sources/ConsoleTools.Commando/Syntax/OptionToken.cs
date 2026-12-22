namespace DustInTheWind.ConsoleTools.Commando.Syntax;

/// <summary>
/// One option, like <c>--value</c>, <c>--value=12</c>, <c>-v</c> or <c>/value:12</c>.
/// </summary>
/// <remarks>
/// An option without an inline value may take the next token as its value. The core decides it, from the type of
/// the parameter: a flag never does.
/// </remarks>
/// <param name="RawText">The argument the token comes from, as typed.</param>
/// <param name="Index">The index of that argument in the command line.</param>
/// <param name="Name">The name of the option, without its prefix and without its inline value.</param>
/// <param name="Form">Which declared name of a parameter <paramref name="Name"/> is compared with.</param>
/// <param name="InlineValue">
/// The value written in the same argument, after a separator, or <c>null</c> when there is none.
/// </param>
public sealed record OptionToken(string RawText, int Index, string Name, NameForm Form, string InlineValue = null)
	: CommandLineToken(RawText, Index)
{
	/// <summary>
	/// Gets the name of the option, without its prefix and without its inline value.
	/// </summary>
	public string Name { get; init; } = string.IsNullOrEmpty(Name)
		? throw new ArgumentException("The name of an option cannot be empty.", nameof(Name))
		: Name;
}