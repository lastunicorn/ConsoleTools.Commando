namespace DustInTheWind.ConsoleTools.Commando;

/// <summary>
/// Represents a console command that handles a specific request from the user.
/// The correct command to be executed is identified based on the command line arguments provided
/// by the user in the console.
/// </summary>
/// <typeparam name="TViewModel">
/// The view model that the command returns, displayed by the views that implement <see cref="IView{TViewModel}"/>.
/// </typeparam>
public interface IConsoleCommand<TViewModel>
{
	/// <summary>
	/// When implemented by an inheritor, it executes asynchronously the actions needed for handling
	/// the user's request.
	/// </summary>
	Task<TViewModel> Execute();
}