namespace DustInTheWind.ConsoleTools.Commando.Setup;

/// <summary>
/// A service that the dependency injection container provides to a Commando application, and how the container
/// gets it: by creating an <see cref="ImplementationType"/>, by returning an <see cref="Instance"/>, or by calling a
/// <see cref="Factory"/>. Exactly one of the three is set.
/// </summary>
public sealed class ServiceRegistration
{
	/// <summary>
	/// Gets the type by which the service is resolved.
	/// </summary>
	public Type ServiceType { get; }

	/// <summary>
	/// Gets the type that the container creates for the service, through its public constructor, resolving the
	/// parameters of the constructor as services too. <c>null</c> when the service is an <see cref="Instance"/> or
	/// comes from a <see cref="Factory"/>.
	/// </summary>
	public Type ImplementationType { get; }

	/// <summary>
	/// Gets the object that the container returns each time the service is resolved. It belongs to whoever gave it,
	/// like the application for the console output given to
	/// <see cref="ApplicationBuilderBase{TBuilder}.UseConsoleOutput"/>, so the container must not dispose it.
	/// <c>null</c> when the service is created from an <see cref="ImplementationType"/> or from a <see cref="Factory"/>.
	/// </summary>
	public object Instance { get; }

	/// <summary>
	/// Gets the function that creates the service. It receives a function that resolves a service from the
	/// container. The service may keep it and use it later, so it must stay valid after the call. <c>null</c> when
	/// the service is created from an <see cref="ImplementationType"/> or is an <see cref="Instance"/>.
	/// </summary>
	public Func<Func<Type, object>, object> Factory { get; }

	/// <summary>
	/// Gets how long the container keeps the service that it creates. An <see cref="Instance"/> is a
	/// <see cref="RegistrationLifetime.Singleton"/>.
	/// </summary>
	public RegistrationLifetime Lifetime { get; }

	private ServiceRegistration(Type serviceType, Type implementationType, object instance, Func<Func<Type, object>, object> factory, RegistrationLifetime lifetime)
	{
		ServiceType = serviceType ?? throw new ArgumentNullException(nameof(serviceType));
		ImplementationType = implementationType;
		Instance = instance;
		Factory = factory;
		Lifetime = lifetime;
	}

	internal static ServiceRegistration ForType(Type serviceType, Type implementationType, RegistrationLifetime lifetime)
	{
		if (implementationType == null)
			throw new ArgumentNullException(nameof(implementationType));

		return new ServiceRegistration(serviceType, implementationType, null, null, lifetime);
	}

	internal static ServiceRegistration ForInstance(Type serviceType, object instance)
	{
		if (instance == null)
			throw new ArgumentNullException(nameof(instance));

		return new ServiceRegistration(serviceType, null, instance, null, RegistrationLifetime.Singleton);
	}

	internal static ServiceRegistration ForFactory(Type serviceType, Func<Func<Type, object>, object> factory, RegistrationLifetime lifetime)
	{
		if (factory == null)
			throw new ArgumentNullException(nameof(factory));

		return new ServiceRegistration(serviceType, null, null, factory, lifetime);
	}
}