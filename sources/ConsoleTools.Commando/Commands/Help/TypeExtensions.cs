using DustInTheWind.ConsoleTools.Commando.Conversion;

namespace DustInTheWind.ConsoleTools.Commando.Commands.Help;

internal static class TypeExtensions
{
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
			   type == typeof(ushort);
	}

	public static bool IsReal(this Type type)
	{
		return type == typeof(float) ||
			   type == typeof(double);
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
	/// Names the type of a parameter for the help. A collection is named by the type of its elements, the way the
	/// values are converted.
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

		return type.Name;
	}

	private static string ToListName(Type elementType)
	{
		Type actualType = Nullable.GetUnderlyingType(elementType) ?? elementType;

		if (actualType.IsText())
			return "list-of-texts";

		if (actualType.IsInteger())
			return "list-of-integers";

		if (actualType.IsReal())
			return "list-of-real";

		return "list-of-" + actualType.ToUserFriendlyName();
	}
}