using DustInTheWind.ConsoleTools.Commando.Syntax;

namespace DustInTheWind.ConsoleTools.Commando.Parsing;

/// <summary>
/// The former default syntax. It is now the <see cref="PosixSyntax"/> of the <c>ConsoleTools.Commando</c> package,
/// kept under this name so that the setup packages that default to it keep working. The
/// <c>ConsoleTools.Commando.Parsing</c> package holds only this class, and will be retired.
/// </summary>
[Obsolete("The syntaxes are in the ConsoleTools.Commando package now, in the DustInTheWind.ConsoleTools.Commando.Syntax namespace: use PosixSyntax, the default syntax, or WindowsSyntax. CliSyntax is the POSIX syntax: it no longer accepts the /name options. The ConsoleTools.Commando.Parsing package will be retired.")]
public class CliSyntax : PosixSyntax
{
}