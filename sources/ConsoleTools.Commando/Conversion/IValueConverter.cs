using System.Globalization;

namespace DustInTheWind.ConsoleTools.Commando.Conversion;

/// <summary>
/// Converts the values typed on the command line to a type that Commando cannot convert by itself, or in a way of its
/// own. It is registered for a type on the builder, with <c>AddValueConverter</c>, or given to a single parameter, with
/// <see cref="CommandParameterAttribute.Converter"/>.
/// </summary>
public interface IValueConverter
{
	/// <summary>
	/// Converts a single value: the value of a parameter, or one element of a collection.
	/// </summary>
	/// <param name="value">The value, as typed on the command line. It is never <c>null</c>.</param>
	/// <param name="type">
	/// The type to convert the value to: the type of the parameter, or the type of the elements of a collection.
	/// </param>
	/// <param name="culture">The culture in which the values are read, the parsing culture of the application.</param>
	/// <returns>The value converted to <paramref name="type"/>.</returns>
	/// <remarks>
	/// An exception thrown by the converter makes the value invalid: the run fails with a usage error that names the
	/// parameter.
	/// </remarks>
	object Convert(string value, Type type, CultureInfo culture);
}