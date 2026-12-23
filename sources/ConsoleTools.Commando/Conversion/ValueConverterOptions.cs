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
}