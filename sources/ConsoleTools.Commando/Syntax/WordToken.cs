namespace DustInTheWind.ConsoleTools.Commando.Syntax;

/// <summary>
/// A bare word, like <c>price</c> or <c>notes.txt</c>. The core decides if it is the command name, an operand or
/// the value of the option before it.
/// </summary>
/// <param name="RawText">The argument the token comes from, as typed.</param>
/// <param name="Index">The index of that argument in the command line.</param>
public sealed record WordToken(string RawText, int Index)
	: CommandLineToken(RawText, Index);