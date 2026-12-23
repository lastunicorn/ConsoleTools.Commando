using DustInTheWind.ConsoleTools.Commando.Analysis;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Syntax;

namespace DustInTheWind.ConsoleTools.Commando.Routing;

/// <summary>
/// Finds the command that a command line runs, and gives the tokens of the command line to its parameters. It creates
/// nothing and converts nothing, so it can be used without running the command.
/// </summary>
/// <param name="metadataContext">The commands.</param>
/// <param name="cliSyntax">Compares the names typed on the command line, and writes the parameter names in the usage errors.</param>
public class CommandResolver(MetadataContext metadataContext, ICliSyntax cliSyntax)
{
	private readonly MetadataContext metadataContext = metadataContext ?? throw new ArgumentNullException(nameof(metadataContext));
	private readonly ICliSyntax cliSyntax = cliSyntax ?? throw new ArgumentNullException(nameof(cliSyntax));

	/// <summary>
	/// Finds the command that the command line runs, and binds the tokens to its parameters. The help option, like
	/// <c>--help</c>, and an empty command line resolve to the help command.
	/// </summary>
	/// <exception cref="UnknownCommandException">No command matches the command line.</exception>
	/// <exception cref="MultipleCommandsMatchException">Several commands match the command line.</exception>
	/// <exception cref="ParameterMissingException">The command line does not give a mandatory parameter.</exception>
	/// <exception cref="CommandUsageException">
	/// The tokens cannot be bound to the parameters, like an option given without the value it needs.
	/// </exception>
	public CommandBinding Resolve(TokenizedCommandLine commandLine)
	{
		if (commandLine == null)
			throw new ArgumentNullException(nameof(commandLine));

		RequestAnalysis requestAnalysis = new(commandLine, metadataContext, cliSyntax);

		switch (requestAnalysis.MatchType)
		{
			case RequestMatchType.NoMatch:
				throw new UnknownCommandException(requestAnalysis.CommandName);

			case RequestMatchType.Partial:
			case RequestMatchType.Full:
			case RequestMatchType.Help:
				return requestAnalysis.CreateBinding();

			case RequestMatchType.OnlyName:
				throw new ParameterMissingException(requestAnalysis.CommandName, requestAnalysis.MissingParameterNames);

			case RequestMatchType.InvalidArguments:
				throw requestAnalysis.Error;

			case RequestMatchType.Multiple:
				throw new MultipleCommandsMatchException(requestAnalysis.CommandName);

			default:
				throw new Exception("Invalid RequestMatchType. The analysis of the command failed in an unexpected way.");
		}
	}
}