using System.Text;
using DustInTheWind.ConsoleTools.Commando.Conversion;

namespace DustInTheWind.ConsoleTools.Commando.Commands.Help;

internal static class TypeExtensions
{
	/// <summary>
	/// The words of the types that the values are converted to, other than the texts, the numbers, the flags, the
	/// characters and the enums.
	/// </summary>
	private static readonly Dictionary<Type, string> TypeWords = new()
	{
		[typeof(DateOnly)] = "date",
		[typeof(TimeOnly)] = "time",
		[typeof(DateTime)] = "date-time",
		[typeof(DateTimeOffset)] = "date-time-with-offset",
		[typeof(TimeSpan)] = "duration",
		[typeof(Encoding)] = "encoding",
		[typeof(Guid)] = "guid"
	};

	public static bool IsText(this Type type)
	{
		return type == typeof(string);
	}

	public static bool IsInteger(this Type type)
	{
		return type == typeof(int) ||
			   type == typeof(uint) ||
			   type == typeof(long) ||
			   type == typeof(ulong) ||
			   type == typeof(short) ||
			   type == typeof(ushort) ||
			   type == typeof(byte) ||
			   type == typeof(sbyte);
	}

	public static bool IsReal(this Type type)
	{
		return type == typeof(float) ||
			   type == typeof(double) ||
			   type == typeof(decimal);
	}

	public static bool IsBoolean(this Type type)
	{
		return type == typeof(bool);
	}

	public static bool IsCharacter(this Type type)
	{
		return type == typeof(char);
	}

	public static bool IsNullable(this Type type)
	{
		if (!type.IsGenericType)
			return false;

		Type genericType = type.GetGenericTypeDefinition();
		return genericType == typeof(Nullable<>);
	}

	public static bool IsNullable(this Type type, out Type underlyingType)
	{
		if (!type.IsGenericType)
		{
			underlyingType = null;
			return false;
		}

		Type genericType = type.GetGenericTypeDefinition();
		underlyingType = type.GetGenericArguments().First();
		return genericType == typeof(Nullable<>);
	}

	/// <summary>
	/// Names the type of a parameter for the help, in words that the user can read: <c>text</c>, <c>integer</c>,
	/// <c>real</c>, <c>date</c>, <c>duration</c>, or the values of an enum, like <c>Long|Short</c>. A collection is
	/// named by the type of its elements, the way the values are converted. A type that has no word is named by its
	/// .NET name.
	/// </summary>
	public static string ToUserFriendlyName(this Type type)
	{
		if (CollectionType.TryGetElementType(type, out Type elementType))
			return ToListName(elementType);

		if (type.IsText())
			return "text";

		if (type.IsInteger())
			return "integer";

		if (type.IsReal())
			return "real";

		if (type.IsBoolean())
			return "flag";

		if (type.IsCharacter())
			return "character";

		if (type.IsNullable(out Type underlyingType))
			return underlyingType.ToUserFriendlyName();

		if (type.IsEnum)
			return ToEnumName(type);

		return TypeWords.TryGetValue(type, out string word)
			? word
			: type.Name;
	}

	private static string ToListName(Type elementType)
	{
		Type actualType = Nullable.GetUnderlyingType(elementType) ?? elementType;

		if (actualType.IsText())
			return "list-of-texts";

		if (actualType.IsInteger())
			return "list-of-integers";

		if (actualType.IsEnum)
			return "list-of-(" + ToEnumName(actualType) + ")";

		return "list-of-" + actualType.ToUserFriendlyName();
	}

	/// <summary>
	/// An enum is named by its values, which the user types by their names, the only values the conversion accepts. The
	/// values of a <c>[Flags]</c> enum are listed the same way, which is how the user combines them.
	/// </summary>
	private static string ToEnumName(Type enumType)
	{
		return string.Join("|", Enum.GetNames(enumType));
	}
}