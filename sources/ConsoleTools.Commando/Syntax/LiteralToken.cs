namespace DustInTheWind.ConsoleTools.Commando.Syntax;

/// <summary>
/// A word that the syntax forces to be an operand, like any argument after <c>--</c> in the POSIX syntax. It is
/// never the command name, nor the value of an option.
/// </summary>
/// <param name="RawText">The argument the token comes from, as typed.</param>
/// <param name="Index">The index of that argument in the command line.</param>
public sealed record LiteralToken(string RawText, int Index)
	: CommandLineToken(RawText, Index);