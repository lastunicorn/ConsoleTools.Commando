# How to use the builder?

## Step 1 - Reference the setup package

Reference the setup package of your dependency injection container. It brings in `ConsoleTools.Commando`.

- `ConsoleTools.Commando.Setup.Autofac`
- `ConsoleTools.Commando.Setup.Microsoft`
- `ConsoleTools.Commando.Setup.Ninject`

## Step 2 - Build and run the application

In the `Main` method, use the `ApplicationBuilder` of the package, and return the exit code of the run:

```c#
internal static class Program
{
    public static async Task<int> Main(string[] args)
    {
        return await ApplicationBuilder.Create()
            .RegisterCommandsFrom(typeof(ReadCommand).Assembly) // The assembly containing your commands.
            .RunAsync(args);
    }
}
```

`RunAsync` builds the application, runs it, then disposes the dependency injection container, and with it the
disposable services that the container created, like files or connections. It disposes it whether the run succeeded
or failed. What the container disposes depends on it: Ninject, for example, does not keep the transient services, so it
does not dispose them.

`Build()` returns the `Application` instead, for an application that runs it itself. The builder then keeps the
container: dispose the builder once the application has run.

```c#
await using ApplicationBuilder applicationBuilder = ApplicationBuilder.Create()
    .RegisterCommandsFrom(typeof(ReadCommand).Assembly);

Application application = applicationBuilder.Build();
return await application.RunAsync(args);
```

The builder registers the built-in commands, like `help`, by itself. The other ways to find the commands are
`RegisterCommandsFromAssemblyContaining<T>()` and `RegisterCommandsFromAssemblyContaining(type)`,
`RegisterCommandsFromCurrentAssembly()`, `RegisterCommandsFromEntryAssembly()`, and `RegisterCommandsFrom` with several
assemblies or with a function that returns them. Each one registers the commands and the views found in the assemblies.

## Step 3 - Write the commands

```c#
[NamedCommand("read", Description = "Display the content of a text file.")]
internal class ReadCommand : IConsoleCommand
{
    [NamedParameter("file", ShortName = 'f', Description = "The full path of the file.")]
    public string FilePath { get; set; }

    public Task Execute()
    {
        ...
    }
}
```

See [how to create a new command](how-to-create-new-command.md).

## Options

### The services of the application

`ConfigureServices` registers the services that the commands and the views depend on. It takes the container of the
package: a `ContainerBuilder` (Autofac), an `IServiceCollection` (Microsoft) or an `IKernel` (Ninject). With Microsoft
Dependency Injection:

```c#
return await ApplicationBuilder.Create()
    .RegisterCommandsFrom(typeof(ReadCommand).Assembly)
    .ConfigureServices(x => x.AddTransient<IFileReader, FileReader>())
    .RunAsync(args);
```

The action runs when the application is built, after the Commando services are registered. A service that it
registers replaces the Commando one. With Ninject, two bindings of the same service make resolving it fail, so
replace a Commando service with `kernel.Rebind`.

### The syntax

The application uses the POSIX syntax by default: `--file notes.txt`, `-f notes.txt`. `UseSyntax` chooses another one,
with its options:

```c#
.UseSyntax(new WindowsSyntax()) // app read /file:notes.txt
.UseSyntax(new WindowsSyntax(new WindowsSyntaxOptions { AcceptPosixForms = true })) // --file too
.UseSyntax(new PosixSyntax(new PosixSyntaxOptions { IgnoreCase = true }))
```

`UseSyntax<TSyntax>()` lets the container create the syntax, for one that has dependencies. `UseSyntax(Type)` does the
same with a type known only at run time, like one read from the configuration. The syntaxes are in the
`DustInTheWind.ConsoleTools.Commando.Syntax` namespace. See [syntax](syntax.md).

### The culture

The values of the command line are read in the invariant culture, so that a command line means the same on every
machine: `--price 1.5`, `--date 2026-01-15`. `UseParsingCulture` chooses another culture, for an interactive tool that
wants the formats of its user:

```c#
.UseParsingCulture(CultureInfo.CurrentCulture) // --price 1,5 on a Romanian machine
```

The help of all the commands shows the culture when it is not the invariant one.

### The value converters

`AddValueConverter` converts the values of a type that Commando cannot convert by itself, or in a way of its own. It
takes a function, which receives the value as typed and the parsing culture, or an `IValueConverter`:

```c#
.AddValueConverter((value, culture) => Money.Parse(value, culture))
.AddValueConverter(typeof(Size), new SizeConverter())
```

The converter of a type also converts its nullable form, `Size?`, and the elements of the collections of it,
`List<Size>`. It replaces the built-in conversion of the type, like the one of `DateTime`. A single parameter can have
a converter of its own instead: see [how to create a new command](how-to-create-new-command.md).

### The unknown arguments

An argument that no parameter of the command uses, like a misspelled option, is reported as a warning by default, and
the command still runs with the other arguments. `HandleUnknownArguments` chooses otherwise:

```c#
.HandleUnknownArguments(UnknownArgumentHandling.Error)
```

- `UnknownArgumentHandling.Warn`, the default: a warning on stderr for each one, `Unknown argument: --vlaue`, and the
  command runs.
- `UnknownArgumentHandling.Error`: a usage error, an `UnknownArgumentException`, and the command does not run. It
  suggests the option that was probably meant: `Unknown arguments: --vlaue, 2. Did you mean --value?`
- `UnknownArgumentHandling.Ignore`: nothing is reported, and the command runs.

### The errors

A mistake on the command line, like an unknown command, a missing parameter or an invalid value, is a usage error. It
is written to stderr, followed by a hint to the help command, and the run exits with code 2. `HandleUsageErrors`
reports it in the application's own words, or chooses another exit code:

```c#
.HandleUsageErrors((sender, e) =>
{
    Console.Error.WriteLine(e.Exception.Message);
    e.IsHandled = true;
})
```

Any other failure, like an exception thrown by a command, is written to stderr, and the run exits with code 1.
`HandleExceptions` reports it instead, and sets `IsHandled` and `ExitCode` the same way. With `RunAsync`, it also
receives a failure while building the application, like a service registered by `ConfigureServices` that throws, and a
failure while disposing the container, once the run is over. The run then keeps its exit code when it is not 0, and
exits with code 1 otherwise: `ExitCode` starts at that code.

### The console output

Commando writes its errors and warnings to stderr, so that a redirected or piped output holds only the output of the
commands. It writes them through an `IConsoleOutput`, from the `DustInTheWind.ConsoleTools.Commando.Output`
namespace: the console of the process by default. The help and the views derived from `ViewBase<TViewModel>` write
through it too, their errors and warnings to stderr. `UseConsoleOutput` replaces it, as in a test that checks what the
application writes:

```c#
StringWriter output = new();
StringWriter errors = new();

int exitCode = await ApplicationBuilder.Create()
    .RegisterCommandsFrom(typeof(ReadCommand).Assembly)
    .UseConsoleOutput(new TextWriterConsoleOutput(output, errors))
    .RunAsync(["read", "--file", "notes.txt", "--verbose"]);

// output: what the views of read displayed
// errors: "Unknown argument: --verbose"
```
