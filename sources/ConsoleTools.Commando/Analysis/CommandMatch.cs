using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Syntax;

namespace DustInTheWind.ConsoleTools.Commando.Analysis;

internal class CommandMatch
{
	private readonly string commandName;
	private readonly ICliSyntax cliSyntax;
	private readonly TokenBinding tokenBinding;

	public CommandMatchType MatchType { get; }

	public CommandMetadata Command { get; }

	/// <summary>
	/// The mandatory parameters that the command line does not provide, written as the user types them.
	/// </summary>
	public List<string> MissingParameterNames { get; } = new();

	public IReadOnlyList<string> UnusedArguments => tokenBinding.UnusedArguments;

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

	public void SetParameters(object consoleCommand)
	{
		foreach ((ParameterMetadata parameter, List<string> values) in tokenBinding.Values)
		{
			try
			{
				parameter.SetValues(consoleCommand, values);
			}
			catch (InvalidParameterValueException ex) when (ex.CommandName == null)
			{
				string parameterName = cliSyntax.FormatParameterName(parameter);
				throw new InvalidParameterValueException(commandName, parameterName, ex.Value, ex.InnerException);
			}
		}
	}
}