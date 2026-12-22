namespace DustInTheWind.ConsoleTools.Commando;

/// <summary>
/// Exception thrown when the command line has the name of a command, but not all its mandatory parameters.
/// </summary>
public class ParameterMissingException(string commandName, IReadOnlyList<string> parameterNames)
	: CommandUsageException(commandName, BuildMessage(parameterNames))
{
	/// <summary>
	/// The names of the mandatory parameters that the command line does not provide, written the way the syntax
	/// writes them, like <c>--value</c>, or their display names when they are anonymous.
	/// </summary>
	public IReadOnlyList<string> ParameterNames { get; } = parameterNames ?? [];

	private static string BuildMessage(IReadOnlyList<string> parameterNames)
	{
		switch (parameterNames?.Count ?? 0)
		{
			case 0:
				return Resources.ErrorMessage_ParameterMissing_0;

			case 1:
			{
				string parameterName = parameterNames.First();
				return string.Format(Resources.ErrorMessage_ParameterMissing_1, parameterName);
			}

			case > 1:
			{
				string parameterNamesAsString = string.Join(", ", parameterNames);
				return string.Format(Resources.ErrorMessage_ParameterMissing_N, parameterNamesAsString);
			}

			default:
				return Resources.ErrorMessage_ParameterMissing_0;
		}
	}
}