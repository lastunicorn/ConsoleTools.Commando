# How to use?

Commando creates the commands, their views and their dependencies through a dependency injection container. A setup
package connects it to the container of your choice:

| Container                      | Package                                 |
| ------------------------------ | --------------------------------------- |
| Autofac                        | `ConsoleTools.Commando.Setup.Autofac`   |
| Microsoft Dependency Injection | `ConsoleTools.Commando.Setup.Microsoft` |
| Ninject                        | `ConsoleTools.Commando.Setup.Ninject`   |

Each one brings in `ConsoleTools.Commando`. For another container, see
[how to create a setup component](how-to-create-setup-component.md).

There are two ways to set up the application.

## 1) The builder (recommended)

An `ApplicationBuilder` creates the container, registers the commands, the views and the Commando services in it,
then builds and runs the application:

```c#
return await ApplicationBuilder.Create()
    .RegisterCommandsFrom(typeof(ReadCommand).Assembly)
    .RunAsync(args);
```

It also chooses the syntax, registers the services of the application, and sets the error handlers. See
[how to use the builder](how-to-use-builder-approach.md).

## 2) Your own container

When the application already has a container, an extension method registers Commando in it, and the application
resolves the `Application` from it and runs it. See
[how to register Commando into a container](how-to-use-di-approach.md).

## Then

Write the commands: see [how to create a new command](how-to-create-new-command.md). The command line syntax is
described in [syntax](syntax.md).
