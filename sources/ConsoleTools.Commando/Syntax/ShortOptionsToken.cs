namespace DustInTheWind.ConsoleTools.Commando.Syntax;

/// <summary>
/// Several short options written together, like <c>-abc</c>, <c>-abc=12</c> or <c>-n5</c>.
/// </summary>
/// <remarks>
/// The core expands them letter by letter, since only the core knows which letters take a value. A letter that
/// takes a value takes the text written after it, when it is not the last one: in <c>-n5</c>, <c>n</c> takes
/// <c>5</c>. The last letter takes the inline value, or else the next token.
/// </remarks>
/// <param name="RawText">The argument the token comes from, as typed.</param>
/// <param name="Index">The index of that argument in the command line.</param>
/// <param name="Letters">
/// The letters, without the prefix and without the inline value. They must be written in <paramref name="RawText"/>
/// right after the prefix.
/// </param>
/// <param name="InlineValue">
/// The value written after the letters and a separator, or <c>null</c> when there is none.
/// </param>
public sealed record ShortOptionsToken(string RawText, int Index, string Letters, string InlineValue = null)
	: CommandLineToken(RawText, Index)
{
	/// <summary>
	/// Gets the letters, without the prefix and without the inline value.
	/// </summary>
	public string Letters { get; init; } = string.IsNullOrEmpty(Letters)
		? throw new ArgumentException("The letters of the short options cannot be empty.", nameof(Letters))
		: Letters;

	/// <summary>
	/// Gets the text written after the letter at the specified index, as typed: the next letters, then the
	/// separator and the inline value, if any. In <c>-Dkey=value</c>, the text after <c>D</c> is <c>key=value</c>.
	/// </summary>
	internal string GetTextAfter(int letterIndex)
	{
		if (letterIndex < 0 || letterIndex >= Letters.Length)
			throw new ArgumentOutOfRangeException(nameof(letterIndex));

		int lettersIndex = RawText.IndexOf(Letters, StringComparison.Ordinal);

		return lettersIndex < 0
			? Letters[(letterIndex + 1)..]
			: RawText[(lettersIndex + letterIndex + 1)..];
	}
}