namespace DustInTheWind.ConsoleTools.Commando.Metadata;

/// <summary>
/// What a type is as a command, which tells how it is executed.
/// </summary>
public enum CommandKind
{
	/// <summary>
	/// The type is not a command.
	/// </summary>
	None,

	/// <summary>
	/// A command that implements <see cref="IConsoleCommand"/>. It returns no view model: it is its own.
	/// </summary>
	WithoutViewModel,

	/// <summary>
	/// A command that implements <see cref="IConsoleCommand{TViewModel}"/>, which returns a view model.
	/// </summary>
	WithViewModel
}