namespace DustInTheWind.ConsoleTools.Commando;

/// <summary>
/// Exception thrown when the value given on the command line to a parameter cannot be converted to the type of
/// that parameter.
/// </summary>
public class InvalidParameterValueException(string commandName, string parameterName, string value, Exception innerException = null)
	: CommandUsageException(commandName, BuildMessage(parameterName, value), innerException)
{
	/// <summary>
	/// The name of the parameter, written the way the syntax writes it, like <c>--value</c>, or its display name
	/// when it is anonymous.
	/// </summary>
	public string ParameterName { get; } = parameterName;

	/// <summary>
	/// The value given on the command line, which could not be converted.
	/// </summary>
	public string Value { get; } = value;

	private static string BuildMessage(string parameterName, string value)
	{
		return $"'{value}' is not a valid value for '{parameterName}'.";
	}
}