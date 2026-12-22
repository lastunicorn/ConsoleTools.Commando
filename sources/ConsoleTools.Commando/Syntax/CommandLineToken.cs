namespace DustInTheWind.ConsoleTools.Commando.Syntax;

/// <summary>
/// A token of the command line, made by an <see cref="ICliSyntax"/> from one argument.
/// </summary>
/// <param name="RawText">The argument the token comes from, as typed.</param>
/// <param name="Index">The index of that argument in the command line.</param>
public abstract record CommandLineToken(string RawText, int Index)
{
	/// <summary>
	/// Gets the argument the token comes from, as typed.
	/// </summary>
	public string RawText { get; init; } = RawText ?? throw new ArgumentNullException(nameof(RawText));
}