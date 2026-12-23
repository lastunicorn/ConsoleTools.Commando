using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Syntax;

namespace DustInTheWind.ConsoleTools.Commando.Resolution;

/// <summary>
/// Finds the option that the user probably meant when typing an unknown one, like <c>--value</c> for
/// <c>--vlaue</c>, so that the usage error can suggest it.
/// </summary>
internal static class OptionNameSuggestion
{
	/// <summary>
	/// The most edits a typed name can be away from a declared one: two, like two missing letters, or two pairs of
	/// letters swapped.
	/// </summary>
	private const int MaxDistance = 2;

	/// <summary>
	/// Returns the name of the parameter closest to the typed name, written as the user types it, or <c>null</c> when
	/// none is close enough. A short name is a single letter, so it has nothing close to suggest.
	/// </summary>
	/// <param name="typedName">The name of the unknown option, as typed, without its prefix.</param>
	/// <param name="form">The name that the typed one is compared with.</param>
	/// <param name="parameters">The parameters of the command.</param>
	/// <param name="cliSyntax">Writes the suggested name.</param>
	public static string Find(string typedName, NameForm form, IEnumerable<ParameterMetadata> parameters, ICliSyntax cliSyntax)
	{
		if (form == NameForm.Short)
			return null;

		return parameters
			.Where(x => x.Name != null)
			.Select(x => (x.Name, Distance: ComputeDistance(typedName, x.Name)))
			.Where(x => IsCloseEnough(typedName, x.Distance))
			.OrderBy(x => x.Distance)
			.Select(x => cliSyntax.FormatName(x.Name))
			.FirstOrDefault();
	}

	/// <summary>
	/// Counts the edits that turn one name into the other, without regard to case: a letter added, removed or
	/// replaced, or two letters next to each other swapped, as in <c>vlaue</c>.
	/// </summary>
	private static int ComputeDistance(string first, string second)
	{
		string a = first.ToLowerInvariant();
		string b = second.ToLowerInvariant();
		int[,] distances = new int[a.Length + 1, b.Length + 1];

		for (int i = 0; i <= a.Length; i++)
			distances[i, 0] = i;

		for (int j = 0; j <= b.Length; j++)
			distances[0, j] = j;

		for (int i = 1; i <= a.Length; i++)
		{
			for (int j = 1; j <= b.Length; j++)
			{
				int replaceCost = a[i - 1] == b[j - 1] ? 0 : 1;

				int distance = Math.Min(distances[i - 1, j] + 1, distances[i, j - 1] + 1);
				distance = Math.Min(distance, distances[i - 1, j - 1] + replaceCost);

				bool isSwap = i > 1 && j > 1 && a[i - 1] == b[j - 2] && a[i - 2] == b[j - 1];

				if (isSwap)
					distance = Math.Min(distance, distances[i - 2, j - 2] + 1);

				distances[i, j] = distance;
			}
		}

		return distances[a.Length, b.Length];
	}

	/// <summary>
	/// The edits must touch less than half of the typed name: <c>--ab</c> is not close to <c>--cd</c>, nor
	/// <c>--x</c> to <c>--y</c>.
	/// </summary>
	private static bool IsCloseEnough(string typedName, int distance)
	{
		return distance <= MaxDistance && distance * 2 < typedName.Length;
	}
}