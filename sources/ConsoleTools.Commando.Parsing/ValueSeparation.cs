namespace DustInTheWind.ConsoleTools.Commando.Parsing;

internal static class ValueSeparation
{
	/// <summary>
	/// Splits the text at the first of the separators, so that a value may contain any of them:
	/// <c>value=12:30</c> gives <c>value</c> and <c>12:30</c>. The value is <c>null</c> when there is no separator.
	/// </summary>
	public static (string Name, string Value) SplitAtFirstSeparator(string text, char[] separators)
	{
		int separatorIndex = text.IndexOfAny(separators);

		if (separatorIndex < 0)
			return (text, null);

		string name = text[..separatorIndex];
		string value = text[(separatorIndex + 1)..];

		return (name, value);
	}
}