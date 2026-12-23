using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Syntax;

namespace DustInTheWind.ConsoleTools.Commando.Analysis;

internal class RequestAnalysis
{
	private readonly MetadataContext metadataContext;
	private readonly ICliSyntax cliSyntax;
	private readonly HelpOption helpOption;
	private CommandMatch matchedCommandMatch;

	/// <summary>
	/// The name of the command, as typed on the command line, or <c>null</c> when the command line has none, as for
	/// an anonymous command. When no command matches, it is the word that names no command.
	/// </summary>
	public string CommandName { get; private set; }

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
		this.metadataContext = metadataContext ?? throw new ArgumentNullException(nameof(metadataContext));
		this.cliSyntax = cliSyntax ?? throw new ArgumentNullException(nameof(cliSyntax));

		helpOption = HelpOption.Create(cliSyntax, metadataContext);
		matchedCommandMatch = null;
		MatchType = RequestMatchType.NoMatch;

		CommandMetadata helpCommand = metadataContext.Commands.GetHelpCommand();

		if (commandLine.IsEmpty && helpCommand is { IsEnabled: true })
		{
			matchedCommandMatch = new CommandMatch(null, commandLine.Tokens, helpCommand, cliSyntax, null);
			MatchType = RequestMatchType.Help;
		}
		else if (commandLine.Tokens.FirstOrDefault() is WordToken wordToken)
		{
			AnalyzeWithFirstWord(wordToken, commandLine.Tokens);
		}
		else
		{
			// A command line that starts with an option or a literal, or an empty one with no help command to run.
			IEnumerable<CommandMetadata> anonymousCommands = metadataContext.Commands.GetAllAnonymous();
			Analyze(null, commandLine.Tokens, anonymousCommands);
		}
	}

	/// <summary>
	/// A first word that names a command is the command name. Any other first word is the first operand of an
	/// anonymous command, which then must take operands. When no anonymous command does, the word is reported as an
	/// unknown command, unless the command line asks for its help.
	/// </summary>
	private void AnalyzeWithFirstWord(WordToken wordToken, IReadOnlyList<CommandLineToken> tokens)
	{
		List<CommandMetadata> namedCommands = metadataContext.Commands.GetAllByName(wordToken.RawText, cliSyntax.NameComparer)
			.ToList();

		List<CommandLineToken> argumentTokens = tokens
			.Skip(1)
			.ToList();

		if (namedCommands.Count > 0)
		{
			Analyze(wordToken, argumentTokens, namedCommands);
			return;
		}

		List<CommandMetadata> anonymousCommands = metadataContext.Commands.GetAllAnonymous()
			.Where(HasFirstOperand)
			.ToList();

		if (anonymousCommands.Count > 0)
			Analyze(null, tokens, anonymousCommands);
		else
			Analyze(wordToken, argumentTokens, []);
	}

	/// <param name="commandNameToken">The word that names the candidates, or <c>null</c> for anonymous commands.</param>
	/// <param name="tokens">The tokens to bind to the parameters of the candidates.</param>
	/// <param name="commandMetadataCollection">The candidate commands.</param>
	private void Analyze(WordToken commandNameToken, IReadOnlyList<CommandLineToken> tokens, IEnumerable<CommandMetadata> commandMetadataCollection)
	{
		CommandName = commandNameToken?.RawText;
		CommandsAnalysis commandsAnalysis = new(CommandName, tokens, commandMetadataCollection, cliSyntax, helpOption);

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
		else if (IsHelpRequested(commandsAnalysis, tokens))
		{
			RouteToHelp(commandNameToken);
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

	/// <summary>
	/// A candidate asks for the help when it does not use the help option for a parameter of its own. With no
	/// candidate at all, the help option is looked for in the tokens alone, as for a command with no parameters.
	/// </summary>
	private bool IsHelpRequested(CommandsAnalysis commandsAnalysis, IReadOnlyList<CommandLineToken> tokens)
	{
		if (commandsAnalysis.Matches.Count > 0)
			return commandsAnalysis.HelpRequests.Count > 0;

		TokenBinding tokenBinding = new(CommandName, tokens, [], cliSyntax, helpOption);
		return tokenBinding.IsHelpRequested;
	}

	/// <summary>
	/// Runs the help command instead: for the command named on the command line, or for all the commands when none
	/// is named, as for an anonymous command.
	/// </summary>
	private void RouteToHelp(WordToken commandNameToken)
	{
		CommandMetadata helpCommand = metadataContext.Commands.GetHelpCommand();

		List<CommandLineToken> helpTokens = commandNameToken == null
			? []
			: [commandNameToken];

		matchedCommandMatch = new CommandMatch(helpCommand.Name, helpTokens, helpCommand, cliSyntax, null);
		MatchType = RequestMatchType.Help;
	}

	private static bool HasFirstOperand(CommandMetadata commandMetadata)
	{
		return commandMetadata.EnumerateParameters()
			.Any(x => x.Order == 1);
	}

	/// <summary>
	/// Creates the binding of the command that runs, when the <see cref="MatchType"/> is
	/// <see cref="RequestMatchType.Full"/>, <see cref="RequestMatchType.Partial"/> or <see cref="RequestMatchType.Help"/>.
	/// </summary>
	public CommandBinding CreateBinding()
	{
		return matchedCommandMatch.CreateBinding();
	}
}