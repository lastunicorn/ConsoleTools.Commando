namespace DustInTheWind.ConsoleTools.Commando;

public class CommandAttribute : Attribute
{
	/// <summary>
	/// Gets or sets a short description displayed by the help command.
	/// </summary>
	public string Description { get; set; }

	/// <summary>
	/// Gets or sets a value that specifies if the command is allowed to be executed or not.
	/// If the command is disabled, the system behaves as if this command does not even exist.
	/// </summary>
	public bool Enabled { get; set; } = true;

	/// <summary>
	/// Gets or sets a value that specifies if the command runs when the command line matches it as well as other
	/// commands: each of them uses every argument, and leaves some optional parameters without a value. When none of
	/// them, or more than one, is preferred, the command line is a usage error. A command that gets a value for each
	/// of its parameters still runs before a preferred one that does not.
	/// </summary>
	public bool IsPreferred { get; set; }
}