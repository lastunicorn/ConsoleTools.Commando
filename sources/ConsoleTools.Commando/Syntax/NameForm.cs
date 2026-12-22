namespace DustInTheWind.ConsoleTools.Commando.Syntax;

/// <summary>
/// Which declared name of a parameter the name of an <see cref="OptionToken"/> is compared with.
/// </summary>
public enum NameForm
{
	/// <summary>
	/// The name of the parameter, as in <c>--value</c>.
	/// </summary>
	Long,

	/// <summary>
	/// The short name of the parameter, as in <c>-v</c>.
	/// </summary>
	Short,

	/// <summary>
	/// The name of the parameter, or else its short name, as in <c>/value</c> or <c>/v</c>.
	/// </summary>
	Any
}