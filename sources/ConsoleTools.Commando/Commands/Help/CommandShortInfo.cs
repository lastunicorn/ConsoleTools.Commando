using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Controls;

namespace DustInTheWind.ConsoleTools.Commando.Commands.Help;

public class CommandShortInfo
{
	public string Name { get; }

	public MultilineText Description { get; }

	public CommandShortInfo(CommandMetadata commandMetadata)
	{
		Name = commandMetadata.Name;
		Description = commandMetadata.DescriptionLines.ToList();
	}

	/// <summary>
	/// Describes the commands that share a name, with the description of each one, in their order. A description that
	/// several of them have is written once.
	/// </summary>
	internal CommandShortInfo(IEnumerable<CommandMetadata> commandMetadataCollection)
	{
		List<CommandMetadata> commands = commandMetadataCollection.ToList();

		Name = commands[0].Name;
		Description = commands
			.SelectMany(x => x.DescriptionLines)
			.Distinct()
			.ToList();
	}
}