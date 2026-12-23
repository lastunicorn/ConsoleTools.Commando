using System.Collections;
using System.ComponentModel;
using System.Reflection;
using System.Text;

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

	public Type ParameterType => propertyInfo.PropertyType;

	/// <summary>
	/// Gets a value that specifies if the parameter is a flag, a <c>bool</c> or a <c>bool?</c>. A flag given without
	/// a value is set to <c>true</c>, and it never takes the next argument as its value.
	/// </summary>
	public bool IsFlag => ParameterType == typeof(bool) || ParameterType == typeof(bool?);

	/// <summary>
	/// Gets a value that specifies if the parameter is a list, a <c>List&lt;int&gt;</c> or a <c>List&lt;string&gt;</c>.
	/// A list option can be given several times, and its values are added together.
	/// </summary>
	public bool IsList => ParameterType == typeof(List<int>) || ParameterType == typeof(List<string>);

	public ParameterMetadata(PropertyInfo propertyInfo, CommandParameterAttribute customAttribute)
	{
		this.propertyInfo = propertyInfo ?? throw new ArgumentNullException(nameof(propertyInfo));
		this.customAttribute = customAttribute ?? throw new ArgumentNullException(nameof(customAttribute));
	}

	/// <summary>
	/// Converts the value given on the command line to the type of the parameter, and sets it to the property of the
	/// command. A <c>null</c> value sets a flag to <c>true</c>.
	/// </summary>
	public void SetValue(object consoleCommand, string value)
	{
		SetValues(consoleCommand, [value]);
	}

	/// <summary>
	/// Converts the values given on the command line to the type of the parameter, and sets them to the property of
	/// the command. A list takes the elements of all of them, any other type takes the last one. A <c>null</c> value
	/// sets a flag to <c>true</c>.
	/// </summary>
	public void SetValues(object consoleCommand, IReadOnlyList<string> values)
	{
		if (values == null)
			throw new ArgumentNullException(nameof(values));

		if (values.Count == 0)
			throw new ArgumentException("At least one value is needed.", nameof(values));

		object valueAsObject = IsList
			? ParseList(values)
			: ParseScalar(values[^1]);

		propertyInfo.SetValue(consoleCommand, valueAsObject);
	}

	private IList ParseList(IReadOnlyList<string> values)
	{
		IList list = (IList)Activator.CreateInstance(ParameterType);

		foreach (string value in values)
		{
			IEnumerable items = (IEnumerable)ParseValue(value);

			foreach (object item in items)
				list.Add(item);
		}

		return list;
	}

	private object ParseValue(string value)
	{
		try
		{
			return ConvertValue(value);
		}
		catch (Exception ex)
		{
			string parameterDisplayName = Name ?? DisplayName;
			throw new InvalidParameterValueException(null, parameterDisplayName, value, ex);
		}
	}

	private object ConvertValue(string value)
	{
		bool isListOfNumbers = propertyInfo.PropertyType.IsGenericType && propertyInfo.PropertyType == typeof(List<int>);
		if (isListOfNumbers)
		{
			return value.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
				.Select(int.Parse)
				.ToList();
		}

		bool isListOfStrings = propertyInfo.PropertyType.IsGenericType && propertyInfo.PropertyType == typeof(List<string>);
		if (isListOfStrings)
		{
			return value.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
				.ToList();
		}

		//bool isList = propertyInfo.PropertyType.IsGenericType && propertyInfo.PropertyType.GetGenericTypeDefinition() == typeof(List<>);
		//if (isList)
		//{
		//    Type itemType = propertyInfo.PropertyType.GetGenericArguments()[0];

		//    object list = value.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
		//        .Select(x => Convert.ChangeType(x, itemType, formatProvider))
		//        .ToList();

		//    //Type listType = propertyInfo.PropertyType.GetGenericTypeDefinition();
		//    //return Convert.ChangeType(list, listType);

		//    TypeConverter typeConverter2 = TypeDescriptor.GetConverter(propertyInfo.PropertyType);
		//    return typeConverter2.ConvertFrom(list);
		//}

		if (propertyInfo.PropertyType == typeof(Encoding))
			return Encoding.GetEncoding(value);

		TypeConverter typeConverter = TypeDescriptor.GetConverter(propertyInfo.PropertyType);
		return typeConverter.ConvertFromString(value);
	}

	private object ParseScalar(string value)
	{
		if (IsFlag && value == null)
			return true;

		return ParseValue(value);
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