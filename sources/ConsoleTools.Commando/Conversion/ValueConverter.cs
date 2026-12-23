using System.ComponentModel;
using System.Globalization;
using System.Text;
using DustInTheWind.ConsoleTools.Commando.Metadata;

namespace DustInTheWind.ConsoleTools.Commando.Conversion;

/// <summary>
/// Converts the values typed on the command line, which are text, to the type of the parameters they are given to,
/// in the culture of its options. It is the one place where the values are converted.
/// </summary>
public class ValueConverter
{
	/// <summary>
	/// Gets the culture in which the values are read: the invariant culture, unless the options choose another one.
	/// </summary>
	public CultureInfo Culture { get; }

	/// <summary>
	/// Initializes a new instance of the <see cref="ValueConverter"/> class, which reads the values in the invariant
	/// culture.
	/// </summary>
	public ValueConverter()
		: this(new ValueConverterOptions())
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="ValueConverter"/> class, with the specified options.
	/// </summary>
	public ValueConverter(ValueConverterOptions options)
	{
		if (options == null)
			throw new ArgumentNullException(nameof(options));

		Culture = options.Culture ?? CultureInfo.InvariantCulture;
	}

	/// <summary>
	/// Converts the values given to a parameter on the command line to the type of the parameter, in the
	/// <see cref="Culture"/>. A collection takes the elements of all of them, split at <c>,</c> and <c>;</c>, each one
	/// converted to the element type, and is built as an array, a <see cref="List{T}"/> or a <see cref="HashSet{T}"/>,
	/// as its type asks. Any other type takes the last one. A flag given without a value, which has a <c>null</c> value, is <c>true</c>. An empty value
	/// of a nullable type, like <c>int?</c>, is <c>null</c>.
	/// </summary>
	/// <param name="parameter">The parameter that the values are given to.</param>
	/// <param name="values">The values, as typed, in the order they were given. There is at least one.</param>
	/// <returns>The value to set to the property of the command.</returns>
	/// <exception cref="InvalidParameterValueException">
	/// A value, or an element of a collection, cannot be converted. The exception has no <see cref="CommandUsageException.CommandName"/>, and its
	/// <see cref="InvalidParameterValueException.ParameterName"/> is the declared name of the parameter: the caller,
	/// which knows the command line, writes them as the user typed them.
	/// </exception>
	public object Convert(ParameterMetadata parameter, IReadOnlyList<string> values)
	{
		if (parameter == null)
			throw new ArgumentNullException(nameof(parameter));

		if (values == null)
			throw new ArgumentNullException(nameof(values));

		if (values.Count == 0)
			throw new ArgumentException("At least one value is needed.", nameof(values));

		return parameter.IsList
			? ConvertList(parameter, values)
			: ConvertScalar(parameter, values[^1]);
	}

	private object ConvertList(ParameterMetadata parameter, IReadOnlyList<string> values)
	{
		CollectionType.TryGetElementType(parameter.ParameterType, out Type elementType);

		List<object> elements = values
			.SelectMany(SplitList)
			.Select(x => ConvertValue(parameter, elementType, x))
			.ToList();

		return CollectionType.Create(parameter.ParameterType, elementType, elements);
	}

	private static string[] SplitList(string value)
	{
		return value.Split([',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
	}

	private object ConvertValue(ParameterMetadata parameter, Type type, string value)
	{
		try
		{
			return ConvertText(type, value);
		}
		catch (Exception ex)
		{
			string parameterName = parameter.Name ?? parameter.DisplayName;
			throw new InvalidParameterValueException(null, parameterName, value, ex);
		}
	}

	private object ConvertText(Type type, string value)
	{
		Type underlyingType = Nullable.GetUnderlyingType(type);

		if (underlyingType != null)
		{
			return value.Length == 0
				? null
				: ConvertText(underlyingType, value);
		}

		if (type == typeof(Encoding))
			return Encoding.GetEncoding(value);

		if (type == typeof(DateTime))
			return ParseDateTime(value);

		if (type == typeof(DateTimeOffset))
			return ParseDateTimeOffset(value);

		TypeConverter typeConverter = TypeDescriptor.GetConverter(type);
		return typeConverter.ConvertFromString(null, Culture, value);
	}

	/// <summary>
	/// A time given with an offset, like <c>Z</c> or <c>+02:00</c>, is converted to UTC, with the
	/// <see cref="DateTimeKind.Utc"/> kind, instead of to the local clock of the machine. A time without an offset is
	/// kept as typed, with the <see cref="DateTimeKind.Unspecified"/> kind, for the command to place on the clock it
	/// means.
	/// </summary>
	private DateTime ParseDateTime(string value)
	{
		return DateTime.Parse(value, Culture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AllowWhiteSpaces);
	}

	/// <summary>
	/// A time given without an offset is taken as UTC, instead of with the offset of the machine.
	/// </summary>
	private DateTimeOffset ParseDateTimeOffset(string value)
	{
		return DateTimeOffset.Parse(value, Culture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AllowWhiteSpaces);
	}

	private object ConvertScalar(ParameterMetadata parameter, string value)
	{
		if (parameter.IsFlag && value == null)
			return true;

		return ConvertValue(parameter, parameter.ParameterType, value);
	}
}