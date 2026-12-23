namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

/// <summary>
/// Thrown by <see cref="ContainerStub"/> for a service that a test makes fail.
/// </summary>
internal class ServiceCreationException(Type serviceType)
	: Exception($"The service {serviceType.FullName} could not be created.")
{
}