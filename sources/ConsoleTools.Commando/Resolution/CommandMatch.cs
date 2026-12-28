using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Syntax;

namespace DustInTheWind.ConsoleTools.Commando.Resolution;

internal class CommandMatch
{
	private readonly string commandName;
	private readonly ICliSyntax cliSyntax;
	private readonly TokenBinding tokenBinding;

	public CommandMatchType MatchType { get; }

	/// <summary>
	/// Tells if the command can run with the command line: every mandatory parameter gets a value, and the tokens are
	/// bound with no usage error.
	/// </summary>
	public bool CanRun => MatchType is CommandMatchType.Full or CommandMatchType.Partial;

	public CommandMetadata Command { get; }

	/// <summary>
	/// The mandatory parameters that the command line does not provide, written as the user types them.
	/// </summary>
	public List<string> MissingParameterNames { get; } = new();

	public IReadOnlyList<string> UnknownArguments => tokenBinding.UnknownArguments;

	/// <summary>
	/// The usage error that stops the command line from being bound to the command, like an option given without
	/// the value it needs, or <c>null</c> when there is none.
	/// </summary>
	public CommandUsageException Error => tokenBinding.Error;

	/// <param name="commandName">The name of the command, as typed on the command line.</param>
	/// <param name="tokens">The tokens that follow the command name.</param>
	/// <param name="commandMetadata">The command to match.</param>
	/// <param name="cliSyntax">The syntax of the command line.</param>
	/// <param name="helpOption">The option that asks for the help, or <c>null</c> when there is none.</param>
	public CommandMatch(string commandName, IReadOnlyList<CommandLineToken> tokens, CommandMetadata commandMetadata, ICliSyntax cliSyntax, HelpOption helpOption)
	{
		if (tokens == null)
			throw new ArgumentNullException(nameof(tokens));

		Command = commandMetadata ?? throw new ArgumentNullException(nameof(commandMetadata));
		this.cliSyntax = cliSyntax ?? throw new ArgumentNullException(nameof(cliSyntax));
		this.commandName = commandName;

		List<ParameterMetadata> parameters = Command.EnumerateParameters().ToList();
		tokenBinding = new TokenBinding(commandName, tokens, parameters, cliSyntax, helpOption);

		MatchType = ComputeMatchType(parameters);
	}

	private CommandMatchType ComputeMatchType(List<ParameterMetadata> parameters)
	{
		if (tokenBinding.IsHelpRequested)
			return CommandMatchType.HelpRequested;

		if (tokenBinding.Error != null)
			return CommandMatchType.NoMatch;

		List<ParameterMetadata> unmatchedParameters = parameters
			.Where(x => !tokenBinding.Values.ContainsKey(x))
			.ToList();

		IEnumerable<string> missingParameterNames = unmatchedParameters
			.Where(x => x.IsMandatory)
			.Select(x => cliSyntax.FormatParameterName(x));

		MissingParameterNames.AddRange(missingParameterNames);

		if (MissingParameterNames.Count > 0)
			return CommandMatchType.NoMatch;

		if (unmatchedParameters.Count > 0)
			return CommandMatchType.Partial;

		return CommandMatchType.Full;
	}

	/// <summary>
	/// Tells if this match is better than the other one, both of them able to run: it uses every argument that the
	/// other one uses, and more, or it uses the same ones and the other one is a partial match, while this one is a
	/// full match, or a partial match of a preferred command, the other command not being preferred. The arguments
	/// come first, so that a command line runs the command that knows all its arguments.
	/// </summary>
	public bool IsBetterThan(CommandMatch other)
	{
		if (other == null)
			throw new ArgumentNullException(nameof(other));

		HashSet<(int Index, string Text)> unknownArguments = tokenBinding.UnknownArgumentPositions.ToHashSet();
		IReadOnlyCollection<(int Index, string Text)> otherUnknownArguments = other.tokenBinding.UnknownArgumentPositions;

		if (unknownArguments.IsProperSubsetOf(otherUnknownArguments))
			return true;

		if (!unknownArguments.SetEquals(otherUnknownArguments) || other.MatchType != CommandMatchType.Partial)
			return false;

		return MatchType == CommandMatchType.Full
			|| (Command.IsPreferred && !other.Command.IsPreferred);
	}

	public CommandBinding CreateBinding()
	{
		Dictionary<ParameterMetadata, IReadOnlyList<string>> values = tokenBinding.Values
			.ToDictionary(x => x.Key, x => (IReadOnlyList<string>)x.Value.AsReadOnly());

		return new CommandBinding(Command, commandName, values, UnknownArguments, tokenBinding.Suggestion);
	}
}