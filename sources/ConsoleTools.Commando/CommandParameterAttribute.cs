namespace DustInTheWind.ConsoleTools.Commando;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class CommandParameterAttribute : Attribute
{
	private bool isMandatory = true;

	[Obsolete("Replaced by the IsMandatory property.")]
	public bool IsOptional { get; set; }

	public bool IsMandatory
	{
		get => isMandatory;
		set
		{
			isMandatory = value;
			IsMandatorySelected = true;
		}
	}

	internal bool IsMandatorySelected { get; private set; }

	public string Description { get; set; }

	/// <summary>
	/// Gets or sets the name of the value, which the help shows instead of the type of the parameter, as written:
	/// <c>yyyy-MM-dd</c>, <c>&lt;path&gt;</c>. For a collection, it names the whole value. <c>null</c>, the default,
	/// shows the type.
	/// </summary>
	public string ValueName { get; set; }

	/// <summary>
	/// Gets or sets the type of the converter of this parameter: a class that implements
	/// <see cref="Conversion.IValueConverter"/>, with a public constructor without parameters. It converts the value
	/// of the parameter, or each element of a collection, instead of the converter of its type. <c>null</c>, the
	/// default, uses the converter of the type.
	/// </summary>
	public Type Converter { get; set; }
}