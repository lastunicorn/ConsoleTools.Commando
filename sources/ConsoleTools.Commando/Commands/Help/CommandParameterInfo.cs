using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Syntax;

namespace DustInTheWind.ConsoleTools.Commando.Commands.Help;

public class CommandParameterInfo
{
	public string Name { get; }

	public char ShortName { get; }

	/// <summary>
	/// The name as the user types it on the command line, like <c>--value</c> or <c>/value</c>, or the display
	/// name of an operand.
	/// </summary>
	public string CommandLineName { get; }

	/// <summary>
	/// The short name as the user types it on the command line, like <c>-v</c> or <c>/v</c>, or <c>null</c> when
	/// the parameter has no short name.
	/// </summary>
	public string CommandLineShortName { get; }

	public int? Order { get; }

	[Obsolete("Replaced by the IsMandatory property.")]
	public bool IsOptional { get; }

	public bool IsMandatory { get; }

	public string DisplayName { get; }

	public string Description { get; }

	public Type ParameterType { get; }

	/// <summary>
	/// The name of the value, shown instead of the type, as written, or <c>null</c> when the type is shown.
	/// </summary>
	public string ValueName { get; }

	/// <summary>
	/// The text of the default value, shown after the description as <c>(default: ...)</c>, or <c>null</c> when none
	/// is shown.
	/// </summary>
	public string DefaultValueText { get; }

	/// <summary>
	/// Initializes a new instance of the <see cref="CommandParameterInfo"/> class.
	/// </summary>
	/// <param name="parameterMetadata">The parameter.</param>
	/// <param name="cliSyntax">Writes the names of the parameter as the user types them.</param>
	public CommandParameterInfo(ParameterMetadata parameterMetadata, ICliSyntax cliSyntax)
	{
		if (parameterMetadata == null)
			throw new ArgumentNullException(nameof(parameterMetadata));
		if (cliSyntax == null)
			throw new ArgumentNullException(nameof(cliSyntax));

		Name = parameterMetadata.Name;
		ShortName = parameterMetadata.ShortName;
		CommandLineName = cliSyntax.FormatParameterName(parameterMetadata);
		CommandLineShortName = cliSyntax.FormatParameterShortName(parameterMetadata);
		DisplayName = parameterMetadata.DisplayName;
		IsOptional = parameterMetadata.IsOptional;
		IsMandatory = parameterMetadata.IsMandatory;
		Order = parameterMetadata.Order;
		Description = parameterMetadata.Description;
		ParameterType = parameterMetadata.ParameterType;
		ValueName = parameterMetadata.ValueName;
		DefaultValueText = parameterMetadata.DefaultValueText;
	}
}