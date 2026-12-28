using System.Collections.Concurrent;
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
	private readonly Dictionary<Type, IValueConverter> converters = new();
	private readonly ConcurrentDictionary<Type, IValueConverter> parameterConverters = new();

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
	/// <exception cref="ArgumentException">A converter is <c>null</c>, or is given for a collection type.</exception>
	public ValueConverter(ValueConverterOptions options)
	{
		if (options == null)
			throw new ArgumentNullException(nameof(options));

		Culture = options.Culture ?? CultureInfo.InvariantCulture;

		foreach ((Type type, IValueConverter converter) in options.Converters ?? new Dictionary<Type, IValueConverter>())
		{
			CheckConvertedType(type, nameof(options));
			converters[type] = converter ?? throw new ArgumentException($"The converter of the type {type.FullName} is null.", nameof(options));
		}
	}

	/// <summary>
	/// The elements of a collection are converted one by one, so a converter of a collection type would never be used.
	/// </summary>
	internal static void CheckConvertedType(Type type, string parameterName)
	{
		if (type == null)
			throw new ArgumentNullException(parameterName);

		if (CollectionType.TryGetElementType(type, out Type elementType))
		{
			string message = $"The elements of a collection, like {type.FullName}, are converted one by one. Give the converter for the type of the elements, {elementType.FullName}, instead.";
			throw new ArgumentException(message, parameterName);
		}
	}

	/// <summary>
	/// Converts the values given to a parameter on the command line to the type of the parameter, in the
	/// <see cref="Culture"/>. A collection takes the elements of all of them, split at <c>,</c> and <c>;</c>, each one
	/// converted to the element type, and is built as an array, a <see cref="List{T}"/> or a <see cref="HashSet{T}"/>,
	/// as its type asks. Any other type takes the last one. A flag given without a value, which has a <c>null</c>
	/// value, is <c>true</c>. An empty value of a nullable type, like <c>int?</c>, is <c>null</c>.
	/// </summary>
	/// <remarks>
	/// A value is converted by the converter of the parameter, given by <see cref="CommandParameterAttribute.Converter"/>,
	/// or else by the converter of its type, from <see cref="ValueConverterOptions.Converters"/>, or else by the
	/// built-in conversion: <see cref="Encoding"/> by its name, <see cref="DateTime"/> and <see cref="DateTimeOffset"/>,
	/// an enum by the names of its values, unless it has a <see cref="TypeConverter"/> of its own, and the
	/// <see cref="TypeConverter"/> of the type for any other one.
	/// </remarks>
	/// <param name="parameter">The parameter that the values are given to.</param>
	/// <param name="values">The values, as typed, in the order they were given. There is at least one.</param>
	/// <returns>The value to set to the property of the command.</returns>
	/// <exception cref="InvalidParameterValueException">
	/// A value, or an element of a collection, cannot be converted. The exception has no
	/// <see cref="CommandUsageException.CommandName"/>, and its <see cref="InvalidParameterValueException.ParameterName"/>
	/// is the declared name of the parameter: the caller, which knows the command line, writes them as the user typed
	/// them.
	/// </exception>
	/// <exception cref="InvalidOperationException">A value converter returns a value of another type.</exception>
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

	/// <summary>
	/// A value that the converters cannot convert is a mistake of the user. A converter that returns a value of another
	/// type is a bug.
	/// </summary>
	private object ConvertValue(ParameterMetadata parameter, Type type, string value)
	{
		IValueConverter parameterConverter = GetParameterConverter(parameter);
		object result;

		try
		{
			result = parameterConverter == null
				? ConvertText(type, value)
				: parameterConverter.Convert(value, type, Culture);
		}
		catch (Exception ex)
		{
			string parameterName = parameter.Name ?? parameter.DisplayName;
			throw new InvalidParameterValueException(null, parameterName, value, ex);
		}

		if (result != null && !type.IsInstanceOfType(result))
		{
			string parameterName = parameter.Name ?? parameter.DisplayName;
			string message = $"The value '{value}' of the parameter '{parameterName}' was converted to a {result.GetType().FullName}, where a {type.FullName} is needed. A value converter returns a value of the type it is given.";
			throw new InvalidOperationException(message);
		}

		return result;
	}

	/// <summary>
	/// The converter of a parameter is created once, and converts all its values.
	/// </summary>
	private IValueConverter GetParameterConverter(ParameterMetadata parameter)
	{
		if (parameter.ConverterType == null)
			return null;

		return parameterConverters.GetOrAdd(parameter.ConverterType, x => (IValueConverter)Activator.CreateInstance(x));
	}

	private object ConvertText(Type type, string value)
	{
		if (converters.TryGetValue(type, out IValueConverter converter))
			return converter.Convert(value, type, Culture);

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

		if (type.IsEnum && typeConverter.GetType() == typeof(EnumConverter))
			return ParseEnum(type, value);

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

	/// <summary>
	/// An enum takes the name of one of its values, case ignored, as the help lists them. A number is refused, since it
	/// may be no value of the enum, and so are names separated by commas, which the <see cref="EnumConverter"/> would
	/// combine. A <c>[Flags]</c> enum takes several names separated by <c>|</c>, and combines them. An enum given a
	/// <see cref="TypeConverter"/> of its own is converted by it instead.
	/// </summary>
	private static object ParseEnum(Type enumType, string value)
	{
		string[] names = enumType.IsDefined(typeof(FlagsAttribute), false)
			? value.Split('|')
			: [value];

		IEnumerable<string> declaredNames = names
			.Select(x => FindEnumName(enumType, x.Trim()));

		return Enum.Parse(enumType, string.Join(",", declaredNames));
	}

	/// <summary>
	/// A name typed as it is declared comes first, so that the names of an enum that differ only by their case stay
	/// apart. Otherwise the case is ignored, if that leaves a single name.
	/// </summary>
	private static string FindEnumName(Type enumType, string name)
	{
		string[] declaredNames = Enum.GetNames(enumType);

		if (declaredNames.Contains(name, StringComparer.Ordinal))
			return name;

		string[] matchingNames = declaredNames
			.Where(x => string.Equals(x, name, StringComparison.OrdinalIgnoreCase))
			.ToArray();

		if (matchingNames.Length == 1)
			return matchingNames[0];

		string message = $"'{name}' does not name a single value of {enumType.FullName}, whose names are {string.Join(", ", declaredNames)}.";
		throw new FormatException(message);
	}

	private object ConvertScalar(ParameterMetadata parameter, string value)
	{
		if (parameter.IsFlag && value == null)
			return true;

		return ConvertValue(parameter, parameter.ParameterType, value);
	}
}