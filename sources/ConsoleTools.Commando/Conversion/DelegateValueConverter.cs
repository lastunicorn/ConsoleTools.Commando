using System.Globalization;

namespace DustInTheWind.ConsoleTools.Commando.Conversion;

/// <summary>
/// A value converter written as a function, as given to the <c>AddValueConverter&lt;T&gt;</c> method of the builder.
/// </summary>
internal class DelegateValueConverter<T>(Func<string, CultureInfo, T> convert) : IValueConverter
{
	private readonly Func<string, CultureInfo, T> convert = convert ?? throw new ArgumentNullException(nameof(convert));

	public object Convert(string value, Type type, CultureInfo culture)
	{
		return convert(value, culture);
	}
}