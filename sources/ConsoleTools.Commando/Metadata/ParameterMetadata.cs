using System.Reflection;
using System.Text;
using DustInTheWind.ConsoleTools.Commando.Conversion;

namespace DustInTheWind.ConsoleTools.Commando.Metadata;

public class ParameterMetadata
{
	private readonly PropertyInfo propertyInfo;
	private readonly CommandParameterAttribute customAttribute;

	private NamedParameterAttribute NamedParameterAttribute => customAttribute as NamedParameterAttribute;

	private AnonymousParameterAttribute AnonymousParameterAttribute => customAttribute as AnonymousParameterAttribute;

	/// <summary>
	/// Gets the property of the command that receives the value of the parameter.
	/// </summary>
	internal PropertyInfo PropertyInfo => propertyInfo;

	public string Name => NamedParameterAttribute?.Name;

	public char ShortName => NamedParameterAttribute?.ShortName ?? (char)0;

	public string DisplayName
	{
		get
		{
			string displayName = AnonymousParameterAttribute?.DisplayName;

			if (displayName != null)
				return displayName;

			int? order = AnonymousParameterAttribute?.Order;

			if (order != null)
				return $"param {order}";

			return propertyInfo.Name.ToKebabCase();
		}
	}

	public int? Order => AnonymousParameterAttribute?.Order;

	[Obsolete("Replaced by the IsMandatory property.")]
	public bool IsOptional => customAttribute.IsMandatorySelected
		? !customAttribute.IsMandatory
		: customAttribute.IsOptional;

	public bool IsMandatory => customAttribute.IsMandatorySelected
		? customAttribute.IsMandatory
		: !customAttribute.IsOptional;

	public string Description => customAttribute.Description;

	/// <summary>
	/// Gets the name of the value, given by <see cref="CommandParameterAttribute.ValueName"/>, which the help shows
	/// instead of the type, or <c>null</c> when the help shows the type.
	/// </summary>
	public string ValueName => customAttribute.ValueName;

	/// <summary>
	/// Gets the text of the default value, given by <see cref="CommandParameterAttribute.DefaultValueText"/>, which
	/// the help shows after the description, or <c>null</c> when it shows none.
	/// </summary>
	public string DefaultValueText => customAttribute.DefaultValueText;

	public Type ParameterType => propertyInfo.PropertyType;

	/// <summary>
	/// Gets the type of the converter given to this parameter by <see cref="CommandParameterAttribute.Converter"/>,
	/// or <c>null</c> when the converter of its type is used.
	/// </summary>
	public Type ConverterType => customAttribute.Converter;

	/// <summary>
	/// Gets a value that specifies if the parameter is a flag, a <c>bool</c> or a <c>bool?</c>. A flag given without
	/// a value is <c>true</c>, and it never takes the next argument as its value.
	/// </summary>
	public bool IsFlag => ParameterType == typeof(bool) || ParameterType == typeof(bool?);

	/// <summary>
	/// Gets a value that specifies if the parameter is a collection of any element type: an array, a
	/// <c>List&lt;T&gt;</c>, a <c>HashSet&lt;T&gt;</c>, or one of their interfaces, like <c>IEnumerable&lt;T&gt;</c>,
	/// <c>IReadOnlyList&lt;T&gt;</c> or <c>ISet&lt;T&gt;</c>. A list option can be given several times, and its values
	/// are added together.
	/// </summary>
	public bool IsList => CollectionType.TryGetElementType(ParameterType, out _);

	public ParameterMetadata(PropertyInfo propertyInfo, CommandParameterAttribute customAttribute)
	{
		this.propertyInfo = propertyInfo ?? throw new ArgumentNullException(nameof(propertyInfo));
		this.customAttribute = customAttribute ?? throw new ArgumentNullException(nameof(customAttribute));
	}

	public override string ToString()
	{
		StringBuilder sb = new();

		if (Name != null)
			sb.Append($"Name = {Name}");

		if (Order != null)
		{
			if (sb.Length > 0)
				sb.Append("; ");

			sb.Append($"Order = {Order}");
		}

		if (sb.Length > 0)
			sb.Append("; ");

		sb.Append($"Optional = {IsOptional}");

		return sb.ToString();
	}
}