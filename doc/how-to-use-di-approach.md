# How to register Commando into a container?

When the application already builds its own dependency injection container, an extension method of the setup package
registers Commando in it: the Commando services, the built-in commands, like `help`, and the commands and views found in
the given assemblies. The application then resolves the `Application` from the container and runs it.

[The builder](how-to-use-builder-approach.md) is the recommended setup: it also reports a failure while building the
container, and offers `UseSyntax`, `HandleExceptions`, `HandleUsageErrors` and `HandleUnknownArguments`. With your own
container, subscribe to the `Application.UnhandledApplicationException` and `Application.UsageError` events instead, and
set `Application.UnknownArgumentHandling`. To write the errors and the warnings elsewhere than the console, register
an `IConsoleOutput` after Commando.

## With Autofac

Reference the `ConsoleTools.Commando.Setup.Autofac` package.

```csharp
ContainerBuilder containerBuilder = new();

Assembly presentationAssembly = typeof(ReadCommand).Assembly; // The assembly containing your commands.
containerBuilder.RegisterCommando(presentationAssembly);

IContainer container = containerBuilder.Build();

Application application = container.Resolve<Application>();
return await application.RunAsync(args);
```

## With Microsoft Dependency Injection

Reference the `ConsoleTools.Commando.Setup.Microsoft` package.

```csharp
ServiceCollection serviceCollection = new();

Assembly presentationAssembly = typeof(ReadCommand).Assembly; // The assembly containing your commands.
serviceCollection.AddCommando(presentationAssembly);

ServiceProvider serviceProvider = serviceCollection.BuildServiceProvider();

Application application = serviceProvider.GetRequiredService<Application>();
return await application.RunAsync(args);
```

## With Ninject

Reference the `ConsoleTools.Commando.Setup.Ninject` package.

```csharp
IKernel kernel = new StandardKernel();

Assembly presentationAssembly = typeof(ReadCommand).Assembly; // The assembly containing your commands.
kernel.RegisterCommando(presentationAssembly);

Application application = kernel.Get<Application>();
return await application.RunAsync(args);
```

## The syntax

The application uses the POSIX syntax by default. An overload takes the type of another one, which the container
creates once:

```csharp
containerBuilder.RegisterCommando(typeof(WindowsSyntax), presentationAssembly);
```

To pass options to the syntax, register an instance of it as `ICliSyntax` after Commando, so that it replaces the
default one. With Ninject, two bindings of the same service make resolving it fail, so use `kernel.Rebind`.

## The culture and the value converters

The values of the command line are read in the invariant culture, with the built-in converters. To read them in
another culture, or to add converters, register a `ValueConverter` instance after Commando, the same way:

```csharp
ValueConverterOptions options = new()
{
    Culture = CultureInfo.CurrentCulture,
    Converters = new Dictionary<Type, IValueConverter> { [typeof(Size)] = new SizeConverter() }
};
serviceCollection.AddSingleton(new ValueConverter(options));
```

## Then

Write the commands: see [how to create a new command](how-to-create-new-command.md).
