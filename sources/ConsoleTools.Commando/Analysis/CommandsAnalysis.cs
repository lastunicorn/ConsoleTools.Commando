using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Syntax;

namespace DustInTheWind.ConsoleTools.Commando.Analysis;

internal class CommandsAnalysis
{
	/// <summary>
	/// The matches of all the candidate commands, in the order of the commands.
	/// </summary>
	public List<CommandMatch> Matches { get; } = new();

	public List<CommandMatch> FullMatches { get; } = new();

	public List<CommandMatch> PartialMatches { get; } = new();

	public CommandsAnalysis(string commandName, IReadOnlyList<CommandLineToken> tokens, IEnumerable<CommandMetadata> commandMetadataCollection, ICliSyntax cliSyntax)
	{
		foreach (CommandMetadata commandMetadata in commandMetadataCollection)
			Analyze(commandName, tokens, commandMetadata, cliSyntax);
	}

	private void Analyze(string commandName, IReadOnlyList<CommandLineToken> tokens, CommandMetadata commandMetadata, ICliSyntax cliSyntax)
	{
		CommandMatch commandMatch = new(commandName, tokens, commandMetadata, cliSyntax);
		Matches.Add(commandMatch);

		switch (commandMatch.MatchType)
		{
			case CommandMatchType.NoMatch:
				break;

			case CommandMatchType.Partial:
				PartialMatches.Add(commandMatch);
				break;

			case CommandMatchType.Full:
				FullMatches.Add(commandMatch);
				break;

			default:
				throw new ArgumentOutOfRangeException();
		}
	}
}