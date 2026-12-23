using System.Globalization;

namespace DustInTheWind.ConsoleTools.Commando.Conversion;

/// <summary>
/// The options of the <see cref="ValueConverter"/>.
/// </summary>
public class ValueConverterOptions
{
	/// <summary>
	/// Gets the culture in which the values typed on the command line are read, like the decimal separator of a
	/// number or the order of the parts of a date. By default, the invariant culture, so that a command line means the
	/// same on every machine: <c>--price 1.5</c>, <c>--date 2026-01-15</c>.
	/// </summary>
	public CultureInfo Culture { get; init; } = CultureInfo.InvariantCulture;

	/// <summary>
	/// Gets the converters of the types that Commando cannot convert by itself, or that it converts in another way.
	/// A converter of a type also converts the nullable form of that type and the elements of the collections of it.
	/// It replaces the built-in conversion of its type, like the one of <see cref="DateTime"/>. A collection type
	/// cannot have one, since its elements are converted one by one.
	/// </summary>
	public IReadOnlyDictionary<Type, IValueConverter> Converters { get; init; } = new Dictionary<Type, IValueConverter>();
}