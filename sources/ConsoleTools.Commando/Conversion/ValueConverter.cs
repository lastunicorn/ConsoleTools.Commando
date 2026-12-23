using System.Collections;
using System.ComponentModel;
using System.Text;
using DustInTheWind.ConsoleTools.Commando.Metadata;

namespace DustInTheWind.ConsoleTools.Commando.Conversion;

/// <summary>
/// Converts the values typed on the command line, which are text, to the type of the parameters they are given to.
/// It is the one place where the values are converted.
/// </summary>
public class ValueConverter
{
	/// <summary>
	/// Converts the values given to a parameter on the command line to the type of the parameter. A list takes the
	/// elements of all of them, split at <c>,</c> and <c>;</c>. Any other type takes the last one. A flag given
	/// without a value, which has a <c>null</c> value, is <c>true</c>.
	/// </summary>
	/// <param name="parameter">The parameter that the values are given to.</param>
	/// <param name="values">The values, as typed, in the order they were given. There is at least one.</param>
	/// <returns>The value to set to the property of the command.</returns>
	/// <exception cref="InvalidParameterValueException">
	/// A value cannot be converted. The exception has no <see cref="CommandUsageException.CommandName"/>, and its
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

	private IList ConvertList(ParameterMetadata parameter, IReadOnlyList<string> values)
	{
		IList list = (IList)Activator.CreateInstance(parameter.ParameterType);

		foreach (string value in values)
		{
			IEnumerable items = (IEnumerable)ConvertValue(parameter, value);

			foreach (object item in items)
				list.Add(item);
		}

		return list;
	}

	private object ConvertValue(ParameterMetadata parameter, string value)
	{
		try
		{
			return ConvertText(parameter.ParameterType, value);
		}
		catch (Exception ex)
		{
			string parameterName = parameter.Name ?? parameter.DisplayName;
			throw new InvalidParameterValueException(null, parameterName, value, ex);
		}
	}

	private object ConvertText(Type type, string value)
	{
		if (type == typeof(List<int>))
		{
			return SplitList(value)
				.Select(int.Parse)
				.ToList();
		}

		if (type == typeof(List<string>))
		{
			return SplitList(value)
				.ToList();
		}

		if (type == typeof(Encoding))
			return Encoding.GetEncoding(value);

		TypeConverter typeConverter = TypeDescriptor.GetConverter(type);
		return typeConverter.ConvertFromString(value);
	}

	private static string[] SplitList(string value)
	{
		return value.Split([',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
	}

	private object ConvertScalar(ParameterMetadata parameter, string value)
	{
		if (parameter.IsFlag && value == null)
			return true;

		return ConvertValue(parameter, value);
	}
}