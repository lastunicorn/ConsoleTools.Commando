namespace DustInTheWind.ConsoleTools.Commando.Parsing;

/// <summary>
/// The former default syntax. It is now the <see cref="PosixSyntax"/>, kept under this name so that the setup
/// packages that default to it keep working.
/// </summary>
[Obsolete("Use PosixSyntax, the default syntax, or WindowsSyntax. CliSyntax is now the POSIX syntax: it no longer accepts the /name options.")]
public class CliSyntax : PosixSyntax
{
}