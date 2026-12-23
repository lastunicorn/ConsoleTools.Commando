using System.Reflection;
using DustInTheWind.ConsoleTools.Commando.Setup;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

/// <summary>
/// A minimal dependency injection container. It resolves only the registered services, so a test that builds and
/// runs an application through it shows that the Commando registrations are complete. The last registration of a
/// service wins. It counts the times it is disposed, and disposes nothing.
/// </summary>
internal class ContainerStub
{
	private readonly Dictionary<Type, ServiceRegistration> registrations = new();
	private readonly Dictionary<Type, object> singletons = new();
	private readonly Func<Type, bool> failsToCreate;
	private readonly Exception disposeException;

	public int DisposeCount { get; private set; }

	public ContainerStub(IEnumerable<ServiceRegistration> registrations, Func<Type, bool> failsToCreate, Exception disposeException)
	{
		foreach (ServiceRegistration registration in registrations)
			this.registrations[registration.ServiceType] = registration;

		this.failsToCreate = failsToCreate;
		this.disposeException = disposeException;
	}

	public object Resolve(Type serviceType)
	{
		if (!registrations.TryGetValue(serviceType, out ServiceRegistration registration))
			throw new InvalidOperationException($"The service {serviceType.FullName} is not registered.");

		if (registration.Instance != null)
			return registration.Instance;

		if (singletons.TryGetValue(serviceType, out object singleton))
			return singleton;

		if (failsToCreate?.Invoke(serviceType) == true)
			throw new ServiceCreationException(serviceType);

		object service = registration.Factory != null
			? registration.Factory(Resolve)
			: Create(registration.ImplementationType);

		if (registration.Lifetime == RegistrationLifetime.Singleton)
			singletons[serviceType] = service;

		return service;
	}

	/// <summary>
	/// Uses the constructor with the most parameters that are all registered services, as Autofac and the Microsoft
	/// container do.
	/// </summary>
	private object Create(Type type)
	{
		ConstructorInfo constructor = type.GetConstructors()
			.Where(x => x.GetParameters().All(parameter => registrations.ContainsKey(parameter.ParameterType)))
			.OrderByDescending(x => x.GetParameters().Length)
			.First();

		object[] arguments = constructor.GetParameters()
			.Select(x => Resolve(x.ParameterType))
			.ToArray();

		return constructor.Invoke(arguments);
	}

	public ValueTask DisposeAsync()
	{
		DisposeCount++;

		return disposeException == null
			? ValueTask.CompletedTask
			: ValueTask.FromException(disposeException);
	}
}