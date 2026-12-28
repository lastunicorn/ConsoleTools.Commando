# ConsoleTools.Commando

[![GitHub Repo](https://img.shields.io/badge/github-repo-blue?logo=github)](https://github.com/lastunicorn/ConsoleTools.Commando) [![GitHub Build](https://img.shields.io/github/actions/workflow/status/lastunicorn/ConsoleTools.Commando/build-master.yml?logo=github)](https://github.com/lastunicorn/ConsoleTools.Commando/actions/workflows/build-master.yml) [![NuGet Version](https://img.shields.io/nuget/v/ConsoleTools.Commando?logo=nuget)](https://www.nuget.org/packages/ConsoleTools.Commando) [![NuGet Downloads](https://img.shields.io/nuget/dt/ConsoleTools.Commando?logo=nuget)](https://www.nuget.org/packages/ConsoleTools.Commando)

`ConsoleTools.Commando` is a .NET library that helps you build CLI applications with an MVVM presentation layer.

Each command is a class, and its parameters are properties. Commando splits the command line into tokens, finds the command that matches them, fills in its parameters, runs it and passes its result, the view model, to the views that display it.

## Installation

Install the setup package of your dependency injection container. It brings in `ConsoleTools.Commando`, which holds the syntaxes too.

| Container | Package | Repository |
|---|---|---|
| Autofac | `ConsoleTools.Commando.Setup.Autofac` | [consoletools-commando-setup-autofac](https://github.com/lastunicorn/consoletools-commando-setup-autofac) |
| Microsoft Dependency Injection | `ConsoleTools.Commando.Setup.Microsoft` | [consoletools-commando-setup-microsoft](https://github.com/lastunicorn/consoletools-commando-setup-microsoft) |
| Ninject | `ConsoleTools.Commando.Setup.Ninject` | [consoletools-commando-setup-ninject](https://github.com/lastunicorn/consoletools-commando-setup-ninject) |

For example, with Autofac:

Package Manager:

```powershell
Install-Package ConsoleTools.Commando.Setup.Autofac
```

.NET CLI:

```bash
dotnet add package ConsoleTools.Commando.Setup.Autofac
```

To use another container, reference `ConsoleTools.Commando` directly and write the builder the setup packages have: derive it from `ApplicationBuilderBase<TBuilder>`, in the `DustInTheWind.ConsoleTools.Commando.Setup` namespace, and implement `BuildContainer`, which registers the Commando services in the container, and returns how to resolve one and how to dispose the container. See [how to create a setup component](doc/how-to-create-setup-component.md).

## Runtime Requirements

- Library target framework: `.NET 8.0` (`net8.0`)

## Features

- **Commands as classes** - a command implements `IConsoleCommand`, or `IConsoleCommand<TViewModel>` when it returns a view model for its views.
- **Named and anonymous commands** - a `[NamedCommand("read")]` command runs with `app read ...`. An `[AnonymousCommand]` runs when the command line starts with an option, with `--`, or with a word that names no command, which becomes its first operand. Several commands can share a name: the one that uses every argument runs. With a `bars` command that has a `--data` option, and another one that has `--data` and `--output`, `app bars --data x` runs the first and `app bars --data x --output y` the second. When both use every argument, the one that gets a value for each of its parameters runs. `app help bars` describes both.
- **Parameters as properties** - `[NamedParameter("file", ShortName = 'f')]` takes `--file <value>` or `-f <value>`, and `[AnonymousParameter(Order = 1)]` takes the first operand. A parameter is mandatory unless it sets `IsMandatory = false`.
- **Value conversion** - argument values are converted to the type of the property, including `Encoding` and collections of any element type, like `string[]`, `IReadOnlyList<decimal>` or `ISet<DateOnly>`, in the invariant culture by default (`UseParsingCulture` chooses another one). A `DateTime` given with an offset is converted to UTC. An `IValueConverter`, registered with `AddValueConverter` or given to a parameter with `Converter = typeof(...)`, converts a type of the application.
- **Views** - each `IView<TViewModel>` of the returned view model displays it. `ViewBase<TViewModel>` adds helpers for writing to the console: `WriteError` and `WriteWarning` to stderr, the others to stdout.
- **Built-in help** - the `help` command describes the available commands and their parameters, naming the type of each one in a word, like `real`, `date` or `Long|Short`, and the default value of an optional one. It also runs when the command line is empty, and for the help option: `app read --help` or `app read -h` (`app read /?` with the Windows syntax) shows the help of `read`, whatever else the command line holds.
- **POSIX syntax by default** - `--name value`, `--name=value`, `-n value`, short options together like `-abc` or `-n5`, and `--` to treat the rest as operands. An argument starting with `/`, like an absolute path, is a plain value. A flag never takes the next argument, and any other option takes it whatever it looks like (`--by -5`), since the values are bound once the parameter types are known.
- **Replaceable syntax** - the syntax only splits the command line into tokens, behind the `ICliSyntax` interface. The core package has both syntaxes, in the `DustInTheWind.ConsoleTools.Commando.Syntax` namespace: `PosixSyntax`, the default, and `WindowsSyntax` (`/name:value`, case-insensitive names), for applications that run only on Windows. The help and the error messages write the names the way the chosen syntax does.
- **Application events** - `Starting`, `Ended`, `UsageError` and `UnhandledApplicationException`. The builder sets the handlers of the last two with `HandleUsageErrors` and `HandleExceptions`.
- **Usage errors** - a mistake on the command line, like an unknown command, a missing parameter or an invalid value, is written to stderr with a hint to the help command, and exits with code 2. The `UsageError` event lets the application report it in its own words.
- **Unknown arguments** - an argument that no parameter uses is a warning by default, and the command runs. `HandleUnknownArguments(UnknownArgumentHandling.Error)` makes it a usage error that suggests the closest option: `Unknown argument: --vlaue. Did you mean --value?`
- **Exit code** - a view model that implements `IHasExitCode` chooses the exit code of a successful run, like 1 for a search that found nothing. Any other failure exits with code 1, or the code chosen by the `UnhandledApplicationException` handler. `RunAsync` returns it.
- **Errors on stderr** - Commando writes its errors and warnings to stderr, so that a redirected or piped output holds only the output of the commands. It writes them, the help and the views through an `IConsoleOutput`: `UseConsoleOutput(new TextWriterConsoleOutput(output, errors))` captures everything the application writes, as in a test.

## Quick Start

The examples use Autofac. The other setup packages work the same way.

### 1) Create a command

Commando fills in the public properties with the arguments of the command line. When executed, the command returns a view model.

```c#
[NamedCommand("read", Description = "Display the content of a text file.")]
internal class ReadFileCommand : IConsoleCommand<ReadFileViewModel>
{
    [NamedParameter("file", ShortName = 'f', Description = "The full path of the file.")]
    public string FilePath { get; set; }

    public Task<ReadFileViewModel> Execute()
    {
        ...
    }
}
```

### 2) Create the view model

A POCO with the data displayed by the view.

```c#
internal class ReadFileViewModel
{
    public string FilePath { get; set; }

    public string Content { get; set; }
}
```

### 3) Create the view

A view implements `IView<TViewModel>`, or extends `ViewBase<TViewModel>`, which provides helper methods for displaying data in the console.

```c#
internal class ReadFileView : ViewBase<ReadFileViewModel>
{
    public override void Display(ReadFileViewModel viewModel)
    {
        ...
    }
}
```

### 4) Build and run the `Application`

```c#
return await ApplicationBuilder.Create()
    .RegisterCommandsFrom(typeof(ReadFileCommand).Assembly) // The assembly containing your commands.
    .RunAsync(args);
```

Then run `app read --file notes.txt`, or `app help` to see the available commands.

`RunAsync` builds the application, runs it, then disposes the dependency injection container, and with it the disposable services that the container created, like files or connections. A failure while building it, like a service registered in `ConfigureServices` that throws, is reported like a failure of a command: through the `HandleExceptions` handler, with exit code 1. `Build()` returns the `Application` instead, for an application that runs it itself, and the builder keeps the container: dispose the builder, with `await using`, once the application has run.

An application that runs only on Windows can use the Windows syntax instead, and take `app read /file:notes.txt`:

```c#
return await ApplicationBuilder.Create()
    .UseSyntax(new WindowsSyntax())
    .RegisterCommandsFrom(typeof(ReadFileCommand).Assembly)
    .RunAsync(args);
```

A syntax takes its options in its constructor, like `new WindowsSyntax(new WindowsSyntaxOptions { AcceptPosixForms = true })`, which accepts `--file` too. `UseSyntax<TSyntax>()` lets the container create the syntax, for one that has dependencies, and `UseSyntax(Type)` does the same with a type known only at run time.

## Demo Projects

Each setup repository includes two sample CLI projects, one for each way to set up the application:

- `Demo.Builder`: sets up the application with the `ApplicationBuilder`, the recommended approach.
- `Demo.DependencyInjection`: registers Commando into the container of an existing application.

See them in the [Autofac](https://github.com/lastunicorn/consoletools-commando-setup-autofac), [Microsoft Dependency Injection](https://github.com/lastunicorn/consoletools-commando-setup-microsoft) and [Ninject](https://github.com/lastunicorn/consoletools-commando-setup-ninject) repositories. You can use them as reference implementations.

## License

This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details.
