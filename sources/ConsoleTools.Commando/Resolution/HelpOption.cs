using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Syntax;

namespace DustInTheWind.ConsoleTools.Commando.Resolution;

/// <summary>
/// The option that asks for the help of a command, like <c>--help</c>, <c>-h</c> or <c>/?</c>. It acts as a flag of
/// every command that does not declare a parameter with the same name or short name.
/// </summary>
internal record HelpOption(string Name, char ShortName)
{
	/// <summary>
	/// Returns the help option of the syntax, or <c>null</c> when it has none, or when no enabled help command is
	/// loaded to show the help.
	/// </summary>
	public static HelpOption Create(ICliSyntax cliSyntax, MetadataContext metadataContext)
	{
		bool hasHelpOption = cliSyntax.HelpOptionName != null || cliSyntax.HelpOptionShortName != 0;

		if (!hasHelpOption)
			return null;

		CommandMetadata helpCommand = metadataContext.Commands.GetHelpCommand();

		if (helpCommand is not { IsEnabled: true })
			return null;

		return new HelpOption(cliSyntax.HelpOptionName, cliSyntax.HelpOptionShortName);
	}

	/// <summary>
	/// Tells if an option written on the command line is the help option, comparing its name with
	/// <see cref="Name"/> or <see cref="ShortName"/>, as its <see cref="NameForm"/> allows.
	/// </summary>
	public bool IsNamedAs(string name, NameForm form, StringComparer nameComparer)
	{
		bool matchesName = form != NameForm.Short && Name != null && nameComparer.Equals(Name, name);
		bool matchesShortName = form != NameForm.Long && ShortName != 0 && nameComparer.Equals(ShortName.ToString(), name);

		return matchesName || matchesShortName;
	}
}