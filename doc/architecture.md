# Commando - Architecture

Commando turns the arguments of a console application into a call to a command: it finds the command that the command
line names, sets its parameters, runs it, and displays the view model it returns.

The work is split so that the command line syntax can be replaced. One rule keeps the boundary in place:

> The syntax never sees a command. The core never sees a prefix.

## The stages

```mermaid
flowchart LR
    args["string[] args"] --> syntax["Syntax<br/>ICliSyntax"]
    syntax -- "TokenizedCommandLine" --> resolution["Resolution<br/>CommandResolver"]
    metadata[("Metadata<br/>MetadataContext")] -.-> resolution
    resolution -- "CommandBinding" --> execution["Execution<br/>CommandExecutor"]
    execution -- "creates, converts, sets, runs" --> command["Command<br/>IConsoleCommand"]
    command -- "view model" --> views["Views<br/>IView"]
    resolution -. "usage error" .-> reporting["Reporting<br/>Application"]
    execution -. "usage error, exception" .-> reporting
```

`Application.RunAsync(args)` drives them. Before the first run, the setup builds everything they need.

### 0) Setup

Folder `Setup/`.

- `MetadataContext` scans the assemblies of the application by reflection. It finds the commands
  (`CommandMetadata`, with a `ParameterMetadata` for each parameter) and the views (`ViewMetadata`). The setup always
  has it load the Commando assembly too, for the built-in `help` command, which a `[HelpCommand]` of the application
  replaces. Then it is frozen.
- Freezing the metadata checks the declaration of the commands, so that a mistake fails when the application is built,
  not when a user types a command line: two parameters with the same name, an operand without an `Order`, two help
  commands. A `CommandDeclarationException` lists all of them.
- `CommandoServices` makes the list of the services to register in the dependency injection container, as
  `ServiceRegistration` objects: the syntax, the metadata, the `Application`, the resolver, the value converter, the
  console output, the executor, the command factory, and each command and view.
- `ApplicationBuilderBase<TBuilder>` collects the settings (the assemblies, the syntax, the error handlers). It
  hands the list to the container of a setup package, and resolves the `Application` from it. It owns the container,
  which the setup package returns as a `BuiltContainer`: its `RunAsync` disposes it when the run ends, and disposing
  the builder does it after `Build()`.

### 1) Syntax

Folder `Syntax/`.

The syntax, an `ICliSyntax`, splits the arguments into tokens: a `WordToken`, a `LiteralToken` (after `--`), an
`OptionToken` or a `ShortOptionsToken` (like `-abc`). It knows the prefixes and the separators, never the commands.

- `PosixSyntax`, the default, reads `--name value`, `-n value` and `-abc`.
- `WindowsSyntax` reads `/name:value`.

The syntax also compares the names typed by the user with the declared ones (`NameComparer`). It writes the names of
the parameters for the help and the error messages (`FormatName`, `FormatShortName`). And it declares the help option
(`--help`, `-h` or `/?`).

### 2) Resolution

Folder `Resolution/`: `CommandResolver`, over the internal classes of the same folder.

`CommandResolver.Resolve` finds the command that the command line runs, and binds the tokens to its parameters. It
returns a `CommandBinding`: the command, the values given to its parameters, still as typed, and the arguments that no
parameter uses. It creates and converts nothing, so it can be used without running the command.

`CommandLineAnalysis` chooses the candidate commands: the ones named by the first word, or else the anonymous
commands. `CandidateMatches` gives each candidate a `CommandMatch`, whose `TokenBinding` binds the tokens to its
parameters:

- it decides which word is an operand and which one is the value of an option;
- it knows the type of each parameter, so a flag never takes the next word as its value;
- it collects the values of a collection option given several times.

The candidate that uses every argument wins, and between two that do, the one that gets a value for each of its
parameters. When none can run, when several match as well, or when no command is named, the resolver throws a usage
error, a `CommandUsageException`. The help option, and an empty command line, send the run to the help command
instead.

[Syntax](syntax.md) gives the binding rules in full.

### 3) Execution

Folder `Execution/`: `CommandExecutor` and `ICommandFactory`, with `Conversion/ValueConverter`.

`Application` handles the unknown arguments of the binding, as its `UnknownArgumentHandling` says: a warning on stderr
for each one (the default), a usage error that suggests the closest option, or nothing. Then it hands the binding to the
`CommandExecutor`. The executor creates the chosen command through `ICommandFactory`, which resolves it from the
container with its dependencies. The `ValueConverter` converts each value to the type of its property, in the parsing
culture, the invariant one by default, and the executor sets it. Then the executor runs the command.

The executor calls the command and its views through their interfaces, with delegates built once per type, not
through `MethodInfo.Invoke`. So an exception thrown by a command or by a view reaches the reporting as it was thrown,
with its own type and stack trace.

### 4) Views

A command that implements `IConsoleCommand<TViewModel>` returns a view model. The executor creates, through the same
factory, every view that implements `IView<TViewModel>` for exactly that type, and passes the view model to it. A view
may implement `IView<TViewModel>` for several view models. For a command that implements `IConsoleCommand`, the command
itself is the view model. A `null` view model is not displayed.

A view that derives from `EnhancedConsole`, like a `ViewBase<TViewModel>`, writes through the `IConsoleOutput` of the
application: the executor sets its `ConsoleOutput` before it displays the view model. The built-in help writes through
it too, its tables included.

### 5) Reporting

`Application.RunAsync` returns the exit code of the run, and writes it to `Environment.ExitCode`, which it sets to 0
when the run starts:

- a successful run returns the `ExitCode` of the view model when it implements `IHasExitCode`, read after the views,
  or else the exit code set by the command, 0 by default;
- a usage error raises `UsageError`, is written to stderr with a hint to the help command, and returns 2;
- any other exception raises `UnhandledApplicationException`, is written to stderr, and returns 1.

The handlers of the two events can report the error themselves and choose the exit code.

Commando writes its errors and warnings through an `IConsoleOutput` (folder `Output/`), to its `Error` stream, and the
views and the help to its `Out` stream. The default, `SystemConsoleOutput`, writes to the console of the process:
`Console.Out` and `Console.Error`, in color. A `TextWriterConsoleOutput` writes to text writers instead, to capture them
in a test.

## The command and its view model

The command plays the part of a view model in MVVM, or of the page model of a Razor Page: it receives the input,
through its parameters, and does the work, through the services it depends on. The view model that it returns holds
the data to display, and the views display it.

See [how to create a new command](how-to-create-new-command.md).

## Extension points

| Extension point                    | What it changes                                     | How                                                                                                               |
| ---------------------------------- | --------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------- |
| `ICliSyntax`                       | How the command line is written                     | `UseSyntax(...)` on the builder                                                                                   |
| `IView<TViewModel>`                | How a view model is displayed                       | A class in the assemblies of the application                                                                      |
| `IValueConverter`                  | How a value is converted to the type of a parameter | `AddValueConverter(...)` on the builder, for a type, or `Converter = typeof(...)` on the attribute of a parameter |
| `TypeConverter`                    | How a value is converted to the type of a parameter | `[TypeConverter(...)]` on the type of the parameter                                                               |
| `Application` events               | How the errors are reported, and the exit code      | `HandleExceptions` and `HandleUsageErrors` on the builder                                                         |
| `IConsoleOutput`                   | Where the views, the help and the errors write      | `UseConsoleOutput(...)` on the builder                                                                            |
| `ICommandFactory`                  | How the commands and the views are created          | A service registered in `ConfigureServices`                                                                       |
| `ApplicationBuilderBase<TBuilder>` | The dependency injection container                  | A [setup component](how-to-create-setup-component.md)                                                             |
