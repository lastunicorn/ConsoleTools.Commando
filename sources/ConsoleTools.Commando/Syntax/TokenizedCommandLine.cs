namespace DustInTheWind.ConsoleTools.Commando.Syntax;

/// <summary>
/// A command line, split into tokens by an <see cref="ICliSyntax"/>.
/// </summary>
/// <param name="args">The arguments of the command line, as received by <c>Main</c>.</param>
/// <param name="tokens">The tokens, in the order of the arguments they come from.</param>
public class TokenizedCommandLine(IReadOnlyList<string> args, IEnumerable<CommandLineToken> tokens)
{
	/// <summary>
	/// Gets the arguments of the command line, as received by <c>Main</c>.
	/// </summary>
	public IReadOnlyList<string> Args { get; } = args ?? [];

	/// <summary>
	/// Gets the tokens, in the order of the arguments they come from.
	/// </summary>
	public IReadOnlyList<CommandLineToken> Tokens { get; } = tokens?.ToList() ?? throw new ArgumentNullException(nameof(tokens));

	/// <summary>
	/// Gets a value that specifies if the command line has no tokens.
	/// </summary>
	public bool IsEmpty => Tokens.Count == 0;
}