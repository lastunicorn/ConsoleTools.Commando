using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Syntax;

namespace DustInTheWind.ConsoleTools.Commando.Resolution;

internal class CandidateMatches
{
	/// <summary>
	/// The matches of all the candidate commands, in the order of the commands.
	/// </summary>
	public List<CommandMatch> Matches { get; } = new();

	public List<CommandMatch> FullMatches { get; } = new();

	public List<CommandMatch> PartialMatches { get; } = new();

	/// <summary>
	/// The matches of the candidate commands for which the command line asks for the help.
	/// </summary>
	public List<CommandMatch> HelpRequests { get; } = new();

	public CandidateMatches(string commandName, IReadOnlyList<CommandLineToken> tokens, IEnumerable<CommandMetadata> commandMetadataCollection, ICliSyntax cliSyntax, HelpOption helpOption)
	{
		foreach (CommandMetadata commandMetadata in commandMetadataCollection)
			Analyze(commandName, tokens, commandMetadata, cliSyntax, helpOption);
	}

	private void Analyze(string commandName, IReadOnlyList<CommandLineToken> tokens, CommandMetadata commandMetadata, ICliSyntax cliSyntax, HelpOption helpOption)
	{
		CommandMatch commandMatch = new(commandName, tokens, commandMetadata, cliSyntax, helpOption);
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

			case CommandMatchType.HelpRequested:
				HelpRequests.Add(commandMatch);
				break;

			default:
				throw new ArgumentOutOfRangeException();
		}
	}
}