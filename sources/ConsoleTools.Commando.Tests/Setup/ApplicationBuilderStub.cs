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

	/// <summary>
	/// When set, disposing the container throws it, as a disposable service of the application could.
	/// </summary>
	public Exception DisposeException { get; init; }

	protected override BuiltContainer BuildContainer(IReadOnlyList<ServiceRegistration> registrations)
	{
		Registrations = registrations;

		if (ContainerException != null)
			throw ContainerException;

		Container = new ContainerStub(registrations, FailsToCreate, DisposeException);
		return new BuiltContainer(Container.Resolve, Container.DisposeAsync);
	}
}