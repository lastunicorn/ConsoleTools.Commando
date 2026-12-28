using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Syntax;

namespace DustInTheWind.ConsoleTools.Commando.Resolution;

internal class CandidateMatches
{
	/// <summary>
	/// The matches of all the candidate commands, in the order of the commands.
	/// </summary>
	public List<CommandMatch> Matches { get; } = new();

	/// <summary>
	/// The matches of the candidate commands that can run, and that no other candidate matches better, in the order
	/// of the commands. Several of them are a tie.
	/// </summary>
	public List<CommandMatch> BestMatches { get; }

	/// <summary>
	/// The matches of the candidate commands for which the command line asks for the help.
	/// </summary>
	public List<CommandMatch> HelpRequests { get; } = new();

	public CandidateMatches(string commandName, IReadOnlyList<CommandLineToken> tokens, IEnumerable<CommandMetadata> commandMetadataCollection, ICliSyntax cliSyntax, HelpOption helpOption)
	{
		foreach (CommandMetadata commandMetadata in commandMetadataCollection)
			Analyze(commandName, tokens, commandMetadata, cliSyntax, helpOption);

		BestMatches = FindBestMatches();
	}

	private void Analyze(string commandName, IReadOnlyList<CommandLineToken> tokens, CommandMetadata commandMetadata, ICliSyntax cliSyntax, HelpOption helpOption)
	{
		CommandMatch commandMatch = new(commandName, tokens, commandMetadata, cliSyntax, helpOption);
		Matches.Add(commandMatch);

		if (commandMatch.MatchType == CommandMatchType.HelpRequested)
			HelpRequests.Add(commandMatch);
	}

	/// <summary>
	/// A candidate that uses every argument that another one uses, and more, is a better match. Between two that use
	/// the same arguments, the one that gets a value for each of its parameters is, and between two that both leave
	/// some optional parameters without a value, the one of a preferred command is.
	/// </summary>
	private List<CommandMatch> FindBestMatches()
	{
		List<CommandMatch> runnableMatches = Matches
			.Where(x => x.CanRun)
			.ToList();

		return runnableMatches
			.Where(x => !runnableMatches.Any(y => y.IsBetterThan(x)))
			.ToList();
	}
}