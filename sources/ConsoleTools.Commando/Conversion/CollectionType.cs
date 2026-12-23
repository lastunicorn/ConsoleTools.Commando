using System.Collections;

namespace DustInTheWind.ConsoleTools.Commando.Conversion;

/// <summary>
/// The collection types that a parameter can have, of any element type: an array, a list, a set, or one of their
/// interfaces. Such a parameter can be given several times, and each of its values holds several elements. The
/// converter, the binding and the help all know the collections from here.
/// </summary>
internal static class CollectionType
{
	/// <summary>
	/// The generic types and interfaces that a <see cref="List{T}"/> implements.
	/// </summary>
	private static readonly Type[] ListDefinitions =
	[
		typeof(List<>),
		typeof(IList<>),
		typeof(ICollection<>),
		typeof(IEnumerable<>),
		typeof(IReadOnlyList<>),
		typeof(IReadOnlyCollection<>)
	];

	/// <summary>
	/// The generic types and interfaces that a <see cref="HashSet{T}"/> implements, and a list does not.
	/// </summary>
	private static readonly Type[] SetDefinitions =
	[
		typeof(HashSet<>),
		typeof(ISet<>),
		typeof(IReadOnlySet<>)
	];

	/// <summary>
	/// Tells if the type is a collection, and returns the type of its elements. A <c>string</c> is a single value,
	/// although it is a collection of characters.
	/// </summary>
	public static bool TryGetElementType(Type type, out Type elementType)
	{
		if (type.IsArray && type.GetArrayRank() == 1)
		{
			elementType = type.GetElementType();
			return true;
		}

		if (type.IsGenericType)
		{
			Type definition = type.GetGenericTypeDefinition();

			if (ListDefinitions.Contains(definition) || SetDefinitions.Contains(definition))
			{
				elementType = type.GetGenericArguments()[0];
				return true;
			}
		}

		elementType = null;
		return false;
	}

	/// <summary>
	/// Creates a collection of the specified type with the specified elements: an array for an array, a
	/// <see cref="HashSet{T}"/> for a set, and a <see cref="List{T}"/> for any other collection type.
	/// </summary>
	public static object Create(Type type, Type elementType, IEnumerable<object> elements)
	{
		Type listType = typeof(List<>).MakeGenericType(elementType);
		IList list = (IList)Activator.CreateInstance(listType);

		foreach (object element in elements)
			list.Add(element);

		if (type.IsArray)
		{
			Array array = Array.CreateInstance(elementType, list.Count);
			list.CopyTo(array, 0);
			return array;
		}

		bool isSet = SetDefinitions.Contains(type.GetGenericTypeDefinition());

		if (isSet)
		{
			Type setType = typeof(HashSet<>).MakeGenericType(elementType);
			return Activator.CreateInstance(setType, list);
		}

		return list;
	}
}