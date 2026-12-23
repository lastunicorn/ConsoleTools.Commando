namespace DustInTheWind.ConsoleTools.Commando.Metadata;

public class ViewMetadata
{
	public Type Type { get; }

	public ViewMetadata(Type type)
	{
		Type = type ?? throw new ArgumentNullException(nameof(type));
	}

	/// <summary>
	/// Tells if the type is a view: a type that can be created, not abstract nor a generic class definition like
	/// <c>TableView&lt;T&gt;</c>, and that implements <see cref="IView{TViewModel}"/>, for one or several view models.
	/// </summary>
	public bool IsViewType()
	{
		if (Type.IsAbstract || Type.ContainsGenericParameters)
			return false;

		return EnumerateViewInterfaces().Any();
	}

	private IEnumerable<Type> EnumerateViewInterfaces()
	{
		return Type.GetInterfaces()
			.Where(x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IView<>));
	}

	/// <summary>
	/// Tells if the view displays the specified view model: if it implements <see cref="IView{TViewModel}"/> for
	/// exactly that type, not for a base type of it.
	/// </summary>
	public bool IsViewFor(Type viewModelType)
	{
		return EnumerateViewInterfaces()
			.Any(x => x.GetGenericArguments()[0] == viewModelType);
	}
}