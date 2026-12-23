using DustInTheWind.ConsoleTools.Commando.Setup;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

/// <summary>
/// An application builder over a <see cref="ContainerStub"/>. It keeps the registrations and the container for the
/// assertions.
/// </summary>
internal class ApplicationBuilderStub : ApplicationBuilderBase<ApplicationBuilderStub>
{
	public IReadOnlyList<ServiceRegistration> Registrations { get; private set; }

	public ContainerStub Container { get; private set; }

	/// <summary>
	/// When set, building the container throws it, as a service registered by the application could.
	/// </summary>
	public Exception ContainerException { get; init; }

	/// <summary>
	/// When set, the container throws a <see cref="ServiceCreationException"/> for the services it matches.
	/// </summary>
	public Func<Type, bool> FailsToCreate { get; init; }

	protected override Func<Type, object> BuildContainer(IReadOnlyList<ServiceRegistration> registrations)
	{
		Registrations = registrations;

		if (ContainerException != null)
			throw ContainerException;

		Container = new ContainerStub(registrations, FailsToCreate);
		return Container.Resolve;
	}
}