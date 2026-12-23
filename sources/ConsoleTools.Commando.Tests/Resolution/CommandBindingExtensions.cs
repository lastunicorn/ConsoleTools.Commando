using DustInTheWind.ConsoleTools.Commando.Resolution;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

internal static class CommandBindingExtensions
{
	/// <summary>
	/// Returns the values bound to the option with the specified name, or <c>null</c> when the command line does not
	/// give that option.
	/// </summary>
	public static IReadOnlyList<string> GetOptionValues(this CommandBinding commandBinding, string name)
	{
		return commandBinding.Values
			.Where(x => x.Key.Name == name)
			.Select(x => x.Value)
			.SingleOrDefault();
	}

	/// <summary>
	/// Returns the values bound to the operand with the specified order, or <c>null</c> when the command line does
	/// not give that operand.
	/// </summary>
	public static IReadOnlyList<string> GetOperandValues(this CommandBinding commandBinding, int order)
	{
		return commandBinding.Values
			.Where(x => x.Key.Order == order)
			.Select(x => x.Value)
			.SingleOrDefault();
	}
}