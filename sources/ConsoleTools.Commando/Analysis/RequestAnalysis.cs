using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Syntax;

namespace DustInTheWind.ConsoleTools.Commando.Analysis;

internal class RequestAnalysis
{
	private readonly ICliSyntax cliSyntax;
	private CommandMatch matchedCommandMatch;

	/// <summary>
	/// The name of the command, as typed on the command line, or <c>null</c> when the command line has none, as for
	/// an anonymous command. When no command matches, it is the word that names no command.
	/// </summary>
	public string CommandName { get; private set; }

	public CommandMetadata MatchedCommand => matchedCommandMatch.Command;

	public IReadOnlyList<string> UnusedArguments => matchedCommandMatch.UnusedArguments;

	public RequestMatchType MatchType { get; private set; }

	/// <summary>
	/// The mandatory parameters that the command line does not provide, written as the user types them, when the
	/// <see cref="MatchType"/> is <see cref="RequestMatchType.OnlyName"/>.
	/// </summary>
	public IReadOnlyList<string> MissingParameterNames { get; private set; } = [];

	/// <summary>
	/// The usage error that stops the command line from being bound to the command, when the
	/// <see cref="MatchType"/> is <see cref="RequestMatchType.InvalidArguments"/>.
	/// </summary>
	public CommandUsageException Error { get; private set; }

	public RequestAnalysis(TokenizedCommandLine commandLine, MetadataContext metadataContext, ICliSyntax cliSyntax)
	{
		if (commandLine == null)
			throw new ArgumentNullException(nameof(commandLine));
		if (metadataContext == null)
			throw new ArgumentNullException(nameof(metadataContext));
		this.cliSyntax = cliSyntax ?? throw new ArgumentNullException(nameof(cliSyntax));

		matchedCommandMatch = null;
		MatchType = RequestMatchType.NoMatch;

		if (commandLine.IsEmpty)
		{
			CommandMetadata commandMetadata = metadataContext.Commands.GetHelpCommand();

			matchedCommandMatch = new CommandMatch(null, commandLine.Tokens, commandMetadata, cliSyntax);
			MatchType = RequestMatchType.Help;
		}
		else if (commandLine.Tokens[0] is WordToken wordToken)
		{
			AnalyzeWithFirstWord(wordToken, commandLine.Tokens, metadataContext);
		}
		else
		{
			IEnumerable<CommandMetadata> anonymousCommands = metadataContext.Commands.GetAllAnonymous();
			Analyze(commandLine.Tokens, anonymousCommands);
		}
	}

	/// <summary>
	/// A first word that names a command is the command name. Any other first word is the first operand of an
	/// anonymous command, which then must take operands. When no anonymous command does, the word is reported as an
	/// unknown command.
	/// </summary>
	private void AnalyzeWithFirstWord(WordToken wordToken, IReadOnlyList<CommandLineToken> tokens, MetadataContext metadataContext)
	{
		CommandName = wordToken.RawText;

		List<CommandMetadata> namedCommands = metadataContext.Commands.GetAllByName(wordToken.RawText, cliSyntax.NameComparer)
			.ToList();

		if (namedCommands.Count > 0)
		{
			List<CommandLineToken> argumentTokens = tokens
				.Skip(1)
				.ToList();

			Analyze(argumentTokens, namedCommands);
			return;
		}

		List<CommandMetadata> anonymousCommands = metadataContext.Commands.GetAllAnonymous()
			.Where(HasFirstOperand)
			.ToList();

		if (anonymousCommands.Count == 0)
			return;

		CommandName = null;
		Analyze(tokens, anonymousCommands);
	}

	private void Analyze(IReadOnlyList<CommandLineToken> tokens, IEnumerable<CommandMetadata> commandMetadataCollection)
	{
		CommandsAnalysis commandsAnalysis = new(CommandName, tokens, commandMetadataCollection, cliSyntax);

		if (commandsAnalysis.FullMatches.Count == 1)
		{
			matchedCommandMatch = commandsAnalysis.FullMatches[0];
			MatchType = RequestMatchType.Full;
		}
		else if (commandsAnalysis.FullMatches.Count > 1)
		{
			MatchType = RequestMatchType.Multiple;
		}
		else if (commandsAnalysis.PartialMatches.Count == 1)
		{
			matchedCommandMatch = commandsAnalysis.PartialMatches[0];
			MatchType = RequestMatchType.Partial;
		}
		else if (commandsAnalysis.PartialMatches.Count > 1)
		{
			MatchType = RequestMatchType.Multiple;
		}
		else if (commandsAnalysis.Matches.Count > 0)
		{
			CommandMatch firstMatch = commandsAnalysis.Matches[0];

			if (firstMatch.Error != null)
			{
				MatchType = RequestMatchType.InvalidArguments;
				Error = firstMatch.Error;
			}
			else
			{
				MatchType = RequestMatchType.OnlyName;
				MissingParameterNames = firstMatch.MissingParameterNames;
			}
		}
		else
		{
			MatchType = RequestMatchType.NoMatch;
		}
	}

	private static bool HasFirstOperand(CommandMetadata commandMetadata)
	{
		return commandMetadata.EnumerateParameters()
			.Any(x => x.Order == 1);
	}

	public void SetParameters(object consoleCommand)
	{
		matchedCommandMatch?.SetParameters(consoleCommand);
	}
}