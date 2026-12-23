namespace DustInTheWind.ConsoleTools.Commando.Setup;

/// <summary>
/// How long a dependency injection container keeps a service that it creates.
/// </summary>
public enum RegistrationLifetime
{
	/// <summary>
	/// The container creates a new service each time the service is resolved.
	/// </summary>
	Transient,

	/// <summary>
	/// The container creates the service once, and returns the same object each time it is resolved.
	/// </summary>
	Singleton
}