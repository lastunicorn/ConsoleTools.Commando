using DustInTheWind.ConsoleTools.Commando.Metadata;

namespace DustInTheWind.ConsoleTools.Commando.Syntax;

internal static class CliSyntaxExtensions
{
	/// <summary>
	/// Writes the name of a parameter as the user types it, like <c>--value</c>, or the display name of an operand.
	/// </summary>
	public static string FormatParameterName(this ICliSyntax cliSyntax, ParameterMetadata parameterMetadata)
	{
		return parameterMetadata.Name != null
			? cliSyntax.FormatName(parameterMetadata.Name)
			: parameterMetadata.DisplayName;
	}

	/// <summary>
	/// Writes the short name of a parameter as the user types it, like <c>-v</c>, or <c>null</c> when the parameter
	/// has no short name.
	/// </summary>
	public static string FormatParameterShortName(this ICliSyntax cliSyntax, ParameterMetadata parameterMetadata)
	{
		return parameterMetadata.ShortName == 0
			? null
			: cliSyntax.FormatShortName(parameterMetadata.ShortName);
	}
}