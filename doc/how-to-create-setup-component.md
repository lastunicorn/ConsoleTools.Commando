# How to Create a Setup Component?

A setup component lets an application use Commando with a dependency injection container. The existing ones are good
examples: [Autofac](https://github.com/lastunicorn/consoletools-commando-setup-autofac),
[Microsoft Dependency Injection](https://github.com/lastunicorn/consoletools-commando-setup-microsoft) and
[Ninject](https://github.com/lastunicorn/consoletools-commando-setup-ninject).

The core does the setup: it collects the commands, the syntax and the handlers, and makes the list of the services to
register. A setup component only translates that list for its container. The types are in the
`DustInTheWind.ConsoleTools.Commando.Setup` namespace.

## The services to register

A `ServiceRegistration` is one service. Its `ServiceType` is the type it is resolved by, its `Lifetime` is
`RegistrationLifetime.Transient` or `RegistrationLifetime.Singleton`, and exactly one of these is set:

- `ImplementationType`: the container creates this type, resolving the parameters of its constructor.
- `Instance`: the container returns this object, every time. It belongs to whoever gave it, like the console output
  given to `UseConsoleOutput`, so the container must not dispose it. The Microsoft container does not dispose the
  instances it is given. Autofac does, unless they are registered with `ExternallyOwned()`. Ninject does for the
  constants of the singleton scope, its default for them, so a constant is bound in the transient scope.
- `Factory`: the container calls this function, which creates the service. It receives a function that resolves a
  service from the container. The service may keep it and call it later, as the command factory does, so it must stay
  valid after the call.

With Microsoft Dependency Injection, the translation is:

```c#
internal static class ServiceCollectionExtensions
{
    public static void AddServices(this IServiceCollection serviceCollection, IEnumerable<ServiceRegistration> registrations)
    {
        foreach (ServiceRegistration registration in registrations)
        {
            ServiceDescriptor serviceDescriptor = CreateServiceDescriptor(registration);
            serviceCollection.Add(serviceDescriptor);
        }
    }

    private static ServiceDescriptor CreateServiceDescriptor(ServiceRegistration registration)
    {
        if (registration.Instance != null)
            return new ServiceDescriptor(registration.ServiceType, registration.Instance);

        ServiceLifetime lifetime = registration.Lifetime == RegistrationLifetime.Singleton
            ? ServiceLifetime.Singleton
            : ServiceLifetime.Transient;

        if (registration.Factory != null)
            return new ServiceDescriptor(registration.ServiceType, x => registration.Factory(x.GetRequiredService), lifetime);

        return new ServiceDescriptor(registration.ServiceType, registration.ImplementationType, lifetime);
    }
}
```

## The application builder

Derive the builder from `ApplicationBuilderBase<TBuilder>`, which provides `RegisterCommandsFrom...`, `UseSyntax`,
`UseParsingCulture`, `AddValueConverter`, `UseConsoleOutput`, `HandleExceptions`, `HandleUsageErrors`,
`HandleUnknownArguments`, `Build`, `RunAsync` and `DisposeAsync`. Implement `BuildContainer`: register the services,
build the container, and return it as a `BuiltContainer`, made of a function that resolves a service from it and one
that disposes it. Commando resolves the `Application` through it. It disposes it when the run of `RunAsync` ends, or
when the builder is disposed, after `Build`.

Dispose the container asynchronously when it can be: the Microsoft container, for one, cannot dispose synchronously a
service that implements only `IAsyncDisposable`. A container that has only a `Dispose` method, like a Ninject kernel,
gives it as an `Action`: `new BuiltContainer(x => kernel.Get(x), kernel.Dispose)`.

Add a `ConfigureServices` method for the services of the application, typed for the container. Record the actions,
and run them in `BuildContainer`, after the Commando services. Then the order of the builder calls does not matter, a
service registered by the application replaces the Commando one, and a failure in an action happens in `Build`, where
`RunAsync` reports it through the `HandleExceptions` handler.

```c#
public class ApplicationBuilder : ApplicationBuilderBase<ApplicationBuilder>
{
    private readonly List<Action<IServiceCollection>> configureServicesActions = [];

    public static ApplicationBuilder Create()
    {
        return new ApplicationBuilder();
    }

    public ApplicationBuilder ConfigureServices(Action<IServiceCollection> action)
    {
        if (action == null)
            throw new ArgumentNullException(nameof(action));

        configureServicesActions.Add(action);

        return this;
    }

    protected override BuiltContainer BuildContainer(IReadOnlyList<ServiceRegistration> registrations)
    {
        ServiceCollection serviceCollection = new();
        serviceCollection.AddServices(registrations);

        foreach (Action<IServiceCollection> action in configureServicesActions)
            action(serviceCollection);

        ServiceProvider serviceProvider = serviceCollection.BuildServiceProvider();
        return new BuiltContainer(x => serviceProvider.GetRequiredService(x), serviceProvider.DisposeAsync);
    }
}
```

## Registering into an existing container

An application that builds its container itself needs an extension method that registers Commando in it.
`CommandoServices.CreateRegistrations` makes the same list, from the type of the syntax and the assemblies of the
commands:

```c#
public static void AddCommando(this IServiceCollection serviceCollection, params Assembly[] assemblies)
{
    IReadOnlyList<ServiceRegistration> registrations = CommandoServices.CreateRegistrations(typeof(PosixSyntax), assemblies);
    serviceCollection.AddServices(registrations);
}
```

The application then resolves the `Application` from its container and runs it. It owns that container, and disposes
it itself.
