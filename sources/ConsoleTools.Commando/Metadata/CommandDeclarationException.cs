namespace DustInTheWind.ConsoleTools.Commando.Metadata;

/// <summary>
/// Exception thrown by <see cref="MetadataContext.Freeze"/> when command classes are declared with mistakes, like two
/// parameters with the same name, so that they fail when the application is built, not when a user types a command
/// line. It lists all the mistakes found.
/// </summary>
public class CommandDeclarationException(IReadOnlyList<string> errors)
	: Exception(BuildMessage(errors))
{
	/// <summary>
	/// The mistakes found, one sentence each, naming the command class and its properties.
	/// </summary>
	public IReadOnlyList<string> Errors { get; } = errors ?? [];

	private static string BuildMessage(IReadOnlyList<string> errors)
	{
		IEnumerable<string> lines = (errors ?? [])
			.Select(x => "- " + x)
			.Prepend("The commands are declared with mistakes:");

		return string.Join(Environment.NewLine, lines);
	}
}