# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

`ConsoleTools.Commando` is a .NET library that helps you build CLI applications with an MVVM presentation layer. It is published on nuget.org as `ConsoleTools.Commando`, which holds the syntaxes too. The former `ConsoleTools.Commando.Parsing` package is deprecated on nuget.org and no longer built here: its last version is 3.0.0-alpha.4. The assembly names and the root namespaces have the `DustInTheWind.` prefix (e.g. `DustInTheWind.ConsoleTools.Commando.Resolution`), the package IDs don't.

The solution `ConsoleTools.Commando.slnx` has two projects under `sources/`:

- `ConsoleTools.Commando`: the core library (the syntaxes, commands, metadata, resolution, conversion, execution, views, the built-in help command, and the setup shared by the adapters). Packed. Targets `net8.0`.
- `ConsoleTools.Commando.Tests`: the tests (xUnit v3).

There is no demo project here: the dependency injection adapters, each with its demos, are in their own repositories:

- `ConsoleTools.Commando.Setup.Autofac`: https://github.com/lastunicorn/consoletools-commando-setup-autofac
- `ConsoleTools.Commando.Setup.Microsoft`: https://github.com/lastunicorn/consoletools-commando-setup-microsoft
- `ConsoleTools.Commando.Setup.Ninject`: https://github.com/lastunicorn/consoletools-commando-setup-ninject

They reference `ConsoleTools.Commando` as a NuGet package, and no longer `ConsoleTools.Commando.Parsing` (since their 3.0.0-alpha.3). Their default syntax is `PosixSyntax`.

`Directory.Build.props`, `Directory.Packages.props`, `global.json`, `nuget.config`, `.editorconfig`, the package icon and the ReSharper settings (`ConsoleTools.Commando.sln.DotSettings`) are in the repo root.

## Commands

```bash
dotnet build ConsoleTools.Commando.slnx -c Release
dotnet test ConsoleTools.Commando.slnx -c Release --no-build
dotnet test sources/ConsoleTools.Commando.Tests/ConsoleTools.Commando.Tests.csproj --filter "FullyQualifiedName~CommandResolver_HavingFlagFollowedByWord_Tests"
```

- A build doesn't create packages: run `dotnet pack` on the library project. `Directory.Build.props` sets `Version` to `0.0.0.0`, so local packages come out as `0.0.0` unless `-p:Version=...` is passed.
- `Directory.Build.props` holds the shared build settings (`net8.0`, nullable disabled, implicit usings) and the shared package metadata (authors, license, icon, README, changelog, release notes from `releasenotes.txt`). The library `.csproj` sets only its names (`DustInTheWind.$(MSBuildProjectName)`, package ID `$(MSBuildProjectName)`), `Description`, `PackageTags` and references.
- Package versions are managed centrally in `Directory.Packages.props`. A `PackageReference` in a `.csproj` has no `Version` (that is error NU1008).
- `global.json` requires the .NET 10 SDK (any 10.0.x). It builds the `net8.0` projects too.
- CI (`.github/workflows/build-master.yml`) runs on every push to `master`, the default branch (not on pull requests), on `ubuntu-latest` with .NET 8 and 10. It restores using the root `nuget.config` (nuget.org only), builds in Release, runs the tests against that build and uploads the `.trx` results as an artifact.
- Release: the `dotnet-lib-release` skill picks the version, turns the `Unreleased` section of `CHANGELOG.md` into that version and writes `releasenotes.txt`. After the commit is pushed, creating the tag `v<version>` (like `v3.0.0` or `v3.0.0-alpha.2`) on GitHub starts `.github/workflows/publish-nuget.yml`. It fails unless the latest version in the `CHANGELOG.md` of the tagged commit is that version, so a tag created before the release commit was pushed publishes nothing. Then it builds and tests the solution with that version, packs the library with its symbol package (`.snupkg`) and pushes it to nuget.org with Trusted Publishing: it needs a Trusted Publishing policy on nuget.org for this repository and `publish-nuget.yml`, and the `NUGET_USER` repository secret. The version is never written in the code.

## Architecture

### Request pipeline

`Application.RunAsync(string[] args)` drives this pipeline:

1. **Syntax (`ICliSyntax` → `TokenizedCommandLine`)**: the syntax only splits `args` into tokens. It knows the prefixes and the separators, never the commands. The core library defines the contract in `Syntax/`, so the syntax can be replaced, and the two syntaxes next to it, in the same namespace `DustInTheWind.ConsoleTools.Commando.Syntax`. The application builder chooses it: `UseSyntax(ICliSyntax)`, with an instance and its options, or `UseSyntax<TSyntax>()` and `UseSyntax(Type)`, created by the container, the last for a type known only at run time. Either way it is a singleton, shared by `Application` and the help command.
   - Tokens (`Syntax/`), each keeping its `RawText` and its argument `Index`:
     - `WordToken`: a bare word. The core decides if it is the command name, an operand or an option's value.
     - `LiteralToken`: forced to be an operand (after `--`). Never the command name, nor a value.
     - `OptionToken`: one option, with its `Name`, a `NameForm` (`Long` matches `Name`, `Short` matches `ShortName`, `Any` tries both) and an optional `InlineValue`.
     - `ShortOptionsToken`: a group like `-abc` or `-n5`, expanded by the core.
   - `ICliSyntax` also has `NameComparer` (for command and option names) and `FormatName`/`FormatShortName`, which the help and the usage errors use to write `--value` or `/value`.
   - `HelpOptionName` and `HelpOptionShortName` declare the help option (`--help`/`-h` for `PosixSyntax`, `/?` for `WindowsSyntax`). They are default interface members returning none, so a custom syntax does not have to implement them.
   - Two syntaxes, in `Syntax/` too, over the shared internal `ArgumentsTokenizer`:
     - `PosixSyntax`, the default: `--name`, `-n`, `-abc`, an inline value after the first `=` or `:`, `--` ends the options. A `/path` is a word. Case-sensitive.
     - `WindowsSyntax`: `/name`, an inline value after the first `:` or `=`, case-insensitive. `--name` and `-n` are words unless `WindowsSyntaxOptions.AcceptPosixForms` is set.
   - The arguments are never trimmed.
   - `doc/syntax.md` gives the full token and binding rules.
2. **Metadata (`Metadata/`)**:
   - At setup, `MetadataContext` scans assemblies by reflection, skipping the types it has already loaded.
     - A type is a command if it is a class that is neither abstract nor a generic class definition, and implements `IConsoleCommand` (`CommandKind.WithoutViewModel`) or `IConsoleCommand<T>` (`CommandKind.WithViewModel`).
     - A type is a view if it is neither abstract nor a generic class definition, and implements `IView<T>`, for one or several `T`. `ViewMetadata` looks only at the `IView<>` interfaces.
   - `CommandMetadata` computes its `ParameterMetadata` once: `EnumerateParameters()` returns the same objects at each call.
   - The built-in `Commands/Help/HelpCommand` lives in the Commando assembly. It is registered only if the setup loads that assembly too, which `MetadataContext` does not do on its own.
   - A command class with no command attribute counts as anonymous (`Name == null`). `Enabled = false` hides a command entirely, as `Commands/Empty/EmptyConsoleCommand` does.
   - The context is `Freeze()`d when the app is built, by `ApplicationBuilderBase.Build` or `CommandoServices.CreateRegistrations`. Before it freezes:
     - a `[HelpCommand]` class of the application replaces the built-in one, which is removed;
     - `CommandDeclarationValidator` checks the commands. Any mistake throws `CommandDeclarationException`, which lists them all, and the context stays unfrozen: two parameters with the same name or short name (compared ordinally, since the metadata doesn't know the syntax), two operands with the same `Order`, an operand whose `Order` is below 1 (0 when not set), a property with several parameter attributes, a class that implements `IConsoleCommand<T>` for several `T`, several `[HelpCommand]` classes, a parameter `Converter` that is not an `IValueConverter` or cannot be created with no arguments, a `DefaultValueText` on a mandatory parameter.
   - Once frozen, any load or change throws `ObjectFrozenException`. A second `Freeze()` does nothing.
3. **Resolution (`Resolution/`, namespace `DustInTheWind.ConsoleTools.Commando.Resolution`)**: `CommandResolver.Resolve(TokenizedCommandLine)` finds the command and binds the tokens to its parameters. It returns a `CommandBinding`, or throws the usage error. It creates and converts nothing, so it needs no factory.
   - `CommandBinding` holds:
     - the `Command` (the help command when the help is asked for);
     - the `CommandName` as typed (the help command's name when the help option sends the run there, `null` for an anonymous command or an empty command line);
     - the `Values` of each bound parameter, as typed, keyed by the `ParameterMetadata` objects of the command (a flag given without a value has a `null` value);
     - the `UnknownArguments`: the arguments that no parameter uses;
     - the `Suggestion`: the option closest to the first unknown option that has one, written by the syntax (`--value` for `--vlaue`), or `null`.
   - Internal classes of the same folder do the work: `CommandLineAnalysis` picks the candidates, `CandidateMatches` gives each one a `CommandMatch` against the tokens, and `CommandLineAnalysis` chooses the winner, whose `CommandMatch.CreateBinding` makes the binding. A `CommandMatchType` counts only the parameters: the unknown arguments never make a match partial. They rank the candidates that can run (`CommandMatch.CanRun`: `Full` or `Partial`) before it, through `CommandMatch.IsBetterThan`, and `CandidateMatches.BestMatches` keeps the ones that no other beats.
   - Candidates:
     - An empty command line is routed to `Commands.GetHelpCommand()`, the `[HelpCommand]` (a frozen context has at most one), when it is enabled. Otherwise the candidates are the anonymous commands, as for a line that starts with an option.
     - If the first token is a word that names enabled commands (compared with `NameComparer`), they are the candidates, and the other tokens are their arguments.
     - If it is a word that names no command, it is the first operand of the anonymous commands that have an `Order = 1` operand. When there is none, it is an unknown command.
     - If the first token is anything else (an option, a literal), the candidates are the anonymous commands.
   - Each candidate gets a `CommandMatch`, which binds the tokens to its parameters through a `TokenBinding`:
     - an option is looked up by `Name`, then by `ShortName`, as its `NameForm` allows;
     - a flag (`ParameterMetadata.IsFlag`: `bool` or `bool?`) takes only its inline value. Any other option takes its inline value or else the next token, whatever it looks like, except a `LiteralToken`. None left throws `OptionValueMissingException`;
     - in a `ShortOptionsToken`, a letter that takes a value takes the rest of the argument (`GetTextAfter`), and the last letter takes the inline value or the next token;
     - a collection (`ParameterMetadata.IsList`) collects every occurrence. The collection types, of any element type, are known by the internal `Conversion/CollectionType`: an array, `List<T>`, `IList<T>`, `ICollection<T>`, `IEnumerable<T>`, `IReadOnlyList<T>`, `IReadOnlyCollection<T>`, `HashSet<T>`, `ISet<T>` and `IReadOnlySet<T>`. A `string`, or a class derived from a list, is a single value. A scalar given again with another value throws `OptionRepeatedException`;
     - the words and literals left are the operands. Anonymous parameters take them by 1-based `Order`, so a used operand keeps its slot;
     - an unknown option takes the word after it, and both go to `UnknownArguments`, as typed, in command-line order. For an unknown `OptionToken` with a `Long` or `Any` form, `OptionNameSuggestion` looks for the closest name of the command: at most 2 edits (a letter added, removed or replaced, or two letters swapped, ignoring case), on less than half of the typed name. A tie goes to the parameter declared first;
     - the help option (`Resolution/HelpOption`) acts as a flag of every command that declares no parameter with its name or short name. Binding it sets `IsHelpRequested` and stops the binding, so the rest of the line is not checked. `HelpOption.Create` returns `null`, turning it off, when the syntax has none or no enabled help command is loaded.
   - Resolution order:
     1. of two candidates that can run, the one whose unknown arguments are a proper subset of the other's (compared by argument index and text) is better, whatever their match types. With the same unknown arguments, a full match is better than a partial one (only optional parameters unmatched), and of two partial matches, the one whose command `IsPreferred` is better than one whose command is not. So `bars -d x -o y` runs the `bars` that has `--output`, `sessions --date x` the `sessions` with `--date` rather than one without parameters, and `sessions` the preferred one of two `sessions` whose options are all optional. A single best match wins, several throw `MultipleCommandsMatchException`: the same unknown arguments and both full (preferred or not), or both partial with both commands preferred or neither, or each one using an argument the other does not. `[CommandOrder]` never breaks the tie;
     2. otherwise, when a candidate asks for the help, `ResolveToHelp` runs the help command with the typed command name as its operand (none for an anonymous command, which shows the help of all the commands). With no candidate at all, the help option is looked for in the tokens alone, so `app --help` and `app nosuch --help` reach the help command too;
     3. otherwise the first candidate's binding error is thrown, or else `ParameterMissingException` with its missing mandatory parameters;
     4. no candidate throws `UnknownCommandException`.
   - `CommandResolver` turns the `CommandLineMatchType` of the analysis into the binding or into these exceptions.
   - These are usage errors: they derive from `CommandUsageException`, whose `CommandName` is the name typed on the command line (`CommandLineAnalysis.CommandName`). The help command's `CommandNotFoundException` (`app help nosuch`) is one too. They name the parameters through the syntax: `--value`, or the display name of an operand.
4. **Execution (`Execution/`, namespace `DustInTheWind.ConsoleTools.Commando.Execution`)**: `Application.RunAsync` tokenizes the args, resolves them, and handles the `UnknownArguments` as `Application.UnknownArgumentHandling` says, before the command is created, then calls `CommandExecutor.ExecuteAsync(CommandBinding)`.
   - `UnknownArgumentHandling.Warn`, the default: a yellow `Unknown argument: --vlaue` line on stderr for each one, and the command runs.
   - `Error`: an `UnknownArgumentException` (`Arguments`, `Suggestion`), a usage error: `Unknown arguments: --vlaue, 2. Did you mean --value?`. The command is not created.
   - `Ignore`: nothing, and the command runs.
   - The builder sets it with `HandleUnknownArguments`. The setter, and the builder method, throw `ArgumentOutOfRangeException` for an undefined value.
   - The executor creates the command and its views through `ICommandFactory` (`CreateCommand` and `CreateView`), which resolves them from the DI container. It throws `InvalidOperationException` when the factory returns `null` or an object of another type.
   - It converts the values of each bound parameter with `Conversion/ValueConverter.Convert(ParameterMetadata, values)`, in `ValueConverter.Culture`: `ValueConverterOptions.Culture`, the invariant culture by default, set on the builder with `UseParsingCulture`.
     - Each string goes to the first of: the converter of the parameter (`CommandParameterAttribute.Converter`, created once per converter type), the converter of its type (`ValueConverterOptions.Converters`, set on the builder with `AddValueConverter`; one for `T` also converts `T?` and the elements of collections of `T`), the built-in handling of `Encoding` (by name), `DateTime` (`DateTimeStyles.AdjustToUniversal`: a time with an offset becomes UTC, one without stays as typed, `Unspecified`), `DateTimeOffset` (`AssumeUniversal`: no offset means UTC) and the enums whose `TypeConverter` is the default `EnumConverter` (`ParseEnum`: the name of a value, compared ordinally, else case ignored when that leaves a single name; a number or names separated by commas are refused; a `[Flags]` enum combines names separated by `|`, each one trimmed), and else the `TypeConverter` of the type (`ConvertFromString(null, culture, value)`).
     - An `IValueConverter` gets the value as typed, the type to convert to (the element type for a collection) and the culture. Its exceptions make the value invalid. A value of another type than the one asked for throws `InvalidOperationException`, a bug. A converter cannot be given for a collection type (`ArgumentException`), since the elements are converted one by one.
     - Registered converters are internal `DelegateValueConverter<T>` when given as a `Func<string, CultureInfo, T>`.
     - A collection (`IsList`) takes the elements of all its values, split at `,` and `;` (trimmed, the empty ones dropped), each one converted like a single value of the element type. `CollectionType.Create` builds an array, a `HashSet<T>` for the set types, or a `List<T>` for the other ones. A bad element throws `InvalidParameterValueException` with that element as its `Value`.
     - A nullable type converts as its underlying type, and an empty value is `null`. A flag given without a value is `true`.
     - The help names a parameter's type through `Commands/Help/TypeExtensions.ToUserFriendlyName`, in a word: `text`, `integer` (`byte` and `sbyte` too), `real` (`float`, `double` and `decimal`), `flag`, `character`, `date` (`DateOnly`), `time` (`TimeOnly`), `date-time`, `date-time-with-offset`, `duration` (`TimeSpan`), `encoding` and `guid`, or else its .NET name. A nullable type is named as its underlying type, and an enum by its values, `Long|Short`, a `[Flags]` one too. It knows the collections from `CollectionType` too: `list-of-texts`, `list-of-integers`, or `list-of-` followed by the word of the element type, like `list-of-real`, `list-of-date` or `list-of-(Long|Short)`. The help's `CommandUsageControl` shows the `ValueName` of the parameter instead, when it has one.
     - Any conversion failure throws `InvalidParameterValueException` with no command name, and the executor adds the command name and the formatted parameter name to it.
   - It sets the property with `BindingFlags.DoNotWrapExceptions`, so the exception of a setter arrives as it was thrown.
   - Then it calls `Execute()`: through `IConsoleCommand`, or, for `IConsoleCommand<T>`, through a `Func<object, Task<object>>` built once per command type (`MakeGenericMethod` and `CreateDelegate` over a generic method that casts to the interface) and cached. So the exceptions of a command, and of its views, arrive with their own type and stack trace, a `CommandUsageException` included.
5. **Views**:
   - The `IConsoleCommand<T>` result (the view model) goes to every `IView<T>` whose type argument is exactly that view model type. `ViewMetadata.IsViewFor` ignores inheritance. The executor calls `Display` through an `Action<object, object>` built once per view model type, which casts to that `IView<T>` interface, so a view can display several view models.
   - A `null` view model is not displayed.
   - For a non-generic `IConsoleCommand`, the command object itself is passed as the view model.
   - `ViewBase<T>` extends `EnhancedConsole`, which provides the console output helpers. Before `Display`, the executor sets the `ConsoleOutput` of a view that derives from `EnhancedConsole` to its own `IConsoleOutput`, so a view needs no constructor for it.
6. **Exit code**: `RunAsync` returns the exit code (`Task<int>`).
   - It starts by setting `Environment.ExitCode` to 0, before raising `Starting`, so a run never inherits the code of a previous run in the same process.
   - A successful run returns the `ExitCode` of the view model when it implements `IHasExitCode` (an `IConsoleCommand` is its own view model), read after the views, since `CommandExecutor.ExecuteAsync` returns the view model. Otherwise it returns `Environment.ExitCode` unchanged: 0, unless the command, or a `Starting` handler, set it.
   - A `CommandUsageException` raises `UsageError`. Unless the handler sets `IsHandled`, `RunAsync` writes the message to stderr, with no stack trace, followed by a hint built from the help command: `Run 'app help price' for its parameters.` when the command exists, `Run 'app help' for the list of commands.` otherwise, and nothing when no help command is loaded. The exit code is `UsageErrorEventArgs.ExitCode`, 2 unless the handler changes it.
   - Any other exception raises `UnhandledApplicationException`. Unless the handler sets `IsHandled`, `RunAsync` writes the error to stderr, with its stack trace in Debug builds. The exit code is `UnhandledApplicationExceptionEventArgs.ExitCode`, 1 unless the handler changes it.
   - In every case `RunAsync` writes the exit code to `Environment.ExitCode` and returns it.

### Output

Commando writes through an `IConsoleOutput` (`Output/`, namespace `DustInTheWind.ConsoleTools.Commando.Output`). Its two `IConsoleWriter` streams, `Out` and `Error`, write text in an optional `ConsoleColor`.

- `SystemConsoleOutput`, the default, writes to `Console.Out` and `Console.Error`, read at each write, so `Console.SetOut` and `Console.SetError` still redirect it. A color is set through `Console.ForegroundColor` and restored after the text.
- `TextWriterConsoleOutput` writes to two `TextWriter`s, or to one for both, without colors.
- It is a singleton instance, chosen with `UseConsoleOutput` on the builder.
- `Application` writes its usage errors, its unknown-argument warnings and the unhandled exceptions to `Error`, and the builder writes there the failures of `RunAsync` while building.
- `EnhancedConsole`, the base of `ViewBase<T>`, writes to its `ConsoleOutput`: `WriteError` and `WriteWarning`, with their indentation, to `Error`, everything else to `Out`. Created without an output, it writes to a `SystemConsoleOutput`. The container creates the injected ones with the application's output, through their constructor that takes it.
- The help view gives its `Out` to its controls, which render their `DataGrid`s with `Render` and the internal `ConsoleWriterTablePrinter`, instead of `Display`. Nothing in the core writes to `Console` or `CustomConsole` directly, except `SystemConsoleOutput`, and `CustomConsole` only gives the error and emphasized colors.

### Declaring commands

- Command attributes (all derive from `CommandAttribute`):
  - `[NamedCommand("name", Description = ..., Enabled = ..., IsPreferred = ...)]`. `IsPreferred`, on `CommandAttribute`, exposed by `CommandMetadata.IsPreferred`, breaks only a tie between partial matches.
  - `[AnonymousCommand]`
  - `[HelpCommand("help")]` derives from `NamedCommand` and marks the help command. The built-in one uses it, and a class of the application that uses it replaces the built-in one.
  - `[CommandOrder]` sets the order separately.
- Parameter attributes (both derive from `CommandParameterAttribute`):
  - `[NamedParameter("name", ShortName = 'n')]`
  - `Converter = typeof(...)`, on both, gives the parameter a converter of its own: an `IValueConverter` with a public constructor without parameters. `ParameterMetadata.ConverterType` exposes it.
  - `ValueName = "yyyy-MM-dd"`, on both, is shown by the help instead of the type, as written, for a collection too (the whole value, not an element). `ParameterMetadata.ValueName` and `CommandParameterInfo.ValueName` expose it.
  - `DefaultValueText = "all sessions"`, on both, is shown by the help at the end of the description, as `(default: all sessions)`, or alone when there is no description. It is only text: the help creates no command to read the value of the property. `ParameterMetadata.DefaultValueText` and `CommandParameterInfo.DefaultValueText` expose it.
  - `[AnonymousParameter(Order = 1, DisplayName = ...)]`. `Order` is mandatory: the 1-based position of the operand.
- `IsMandatory` defaults to `true`. `IsOptional` is obsolete but still honored when `IsMandatory` is not set explicitly.

### Setup

The core holds the setup, in `Setup/` (namespace `DustInTheWind.ConsoleTools.Commando.Setup`):

- `ApplicationBuilderBase<TBuilder>`: everything an application builder does, written once. It loads the built-in commands, then `RegisterCommandsFrom...`, `UseSyntax`, `UseParsingCulture`, `AddValueConverter`, `UseConsoleOutput`, `HandleExceptions`, `HandleUsageErrors` and `HandleUnknownArguments` collect the settings.
  - `Build()` freezes the metadata, creates the `ValueConverter` with the parsing culture and the converters, makes the list of `ServiceRegistration`, and calls the abstract `BuildContainer(registrations)`. That registers them in the container, builds it, and returns it as a `BuiltContainer`. `Build` keeps it, resolves the `Application` through it, attaches the handlers and sets its `UnknownArgumentHandling`. A second `Build` throws `InvalidOperationException`, and a `Build` after `DisposeAsync` throws `ObjectDisposedException`.
  - `RunAsync(args)` builds, runs, and then disposes the container, in a `finally`, so after the `Ended` event, whether the run succeeded or failed. A failure while building reaches the `HandleExceptions` handler, with the builder as the sender, and exits with code 1. The container is disposed then too, when it was built before the failure, like an `Application` that cannot be created.
  - A failure while disposing the container reaches the same handler, with the builder as the sender. Its `ExitCode` starts at the exit code of the run when that is not 0, and at 1 otherwise, so a failed run keeps the code of its first failure. Nothing is dropped: it is reported even after a failed run.
  - The builder is `IAsyncDisposable`: `DisposeAsync` disposes the container, for the callers of `Build()` (`await using`). `RunAsync` calls it. Later calls do nothing, and a builder that was not built has nothing to dispose.
- `BuiltContainer`: the container built by an adapter, a sealed `IAsyncDisposable` made of a resolve function and a dispose function, a `Func<ValueTask>` or an `Action` for a container that disposes only synchronously (Ninject). `Resolve` throws `ObjectDisposedException` once it is disposed. Only the first `DisposeAsync` disposes the container, even when it fails.
- `ServiceRegistration`: a `ServiceType`, a `Lifetime` (`RegistrationLifetime.Transient` or `Singleton`), and exactly one of `ImplementationType`, `Instance` or `Factory`. A `Factory` receives the container's resolve function, which it may keep, so the adapter must pass one that stays valid after the call. An `Instance` belongs to whoever gave it (Commando, or the application for `UseSyntax(instance)` and `UseConsoleOutput`), so the container must not dispose it.
- `CommandoServices.CreateRegistrations`: the list itself. Its public overload (a syntax type and the assemblies) serves the legacy setups. The list holds the syntax, the `MetadataContext` instance, the `ValueConverter` instance (a default one, with the invariant culture, for the legacy overload), the `IConsoleOutput` instance (a `SystemConsoleOutput` for the legacy overload) and the `Application` (singletons), and `CommandResolver`, `CommandExecutor`, `EnhancedConsole`, each command and each view (transient). It also holds `ICommandFactory` (a factory of the internal `ContainerCommandFactory`, which resolves the commands and views through the container).

No adapter is left in this repository. Each one, in its own repository, translates the registrations for its container:

- `ApplicationBuilder : ApplicationBuilderBase<ApplicationBuilder>`, with `Create()`, a `ConfigureServices(Action<TContainer>)` that records the action, and `BuildContainer`. That registers the Commando services, then runs the recorded actions, so a service registered by the application comes last and replaces the Commando one (Ninject needs `Rebind` for that). It returns a `BuiltContainer` over the container and its disposal: `DisposeAsync` for Microsoft and Autofac, `Dispose` for Ninject.
- An internal extension that translates a `ServiceRegistration` into the container's registration. An `Instance` is registered so that the container does not dispose it: Autofac needs `ExternallyOwned()`, and Ninject a constant in the transient scope, since it disposes the ones of the singleton scope.
- A legacy extension method, `RegisterCommando` (`AddCommando` for Microsoft), which registers `CommandoServices.CreateRegistrations(...)` into the user's container.

A new builder setting goes in the base class, with no change in the adapters. Only a change to `ServiceRegistration` or to the `BuildContainer` contract has to be made in all three. Each adapter has two demo projects, one per setup approach (Builder or DependencyInjection).

## Conventions

- **Tests**: tests use xUnit v3 (`xunit.v3.mtp-off`, run through VSTest) with FluentAssertions 6.x (version 8 needs a commercial license). `using Xunit` is global, declared in the `.csproj`. They cover the syntaxes (`Tests/Syntax`), the metadata (`Tests/Metadata`), the resolution and the binding (`Tests/Resolution`), the execution (`Tests/Execution`), the conversion (`Tests/Conversion`), the console output (`Tests/Output`), the exit code of `Application.RunAsync` (`Tests/Running`), the names in the help (`Tests/Help`) and the setup (`Tests/Setup`). Each scenario is its own class.
  - Syntax tests (`Tests/Syntax/PosixSyntaxTests`, `Tests/Syntax/WindowsSyntaxTests`) are named `PosixSyntax_Having<Scenario>_Tests` or `WindowsSyntax_Having<Scenario>_Tests`. They tokenize the args, in the constructor or in a `[Theory]`, and compare the tokens, which are records, with `Should().Equal(...)`. The tests are named `WhenTokenized_Then<Expectation>`.
  - Metadata tests are named `MetadataContext_Having<Scenario>_Tests`, `CommandMetadata_Having<Scenario>_Tests` or `ViewMetadata_Having<Scenario>_Tests`. The constructor builds the metadata of private nested classes, and freezes it, catching the `CommandDeclarationException` when the scenario expects one. The tests are named `WhenFrozen_Then<Expectation>`, or `WhenInspected_Then<Expectation>` for a `ViewMetadata`.
  - Resolver tests are named `CommandResolver_Having<Scenario>_Tests`:
    - The constructor builds a `MetadataContext` by hand, adding `CommandMetadata` for private nested command classes (and a private nested `[HelpCommand("help")]` class for the help scenarios), tokenizes the args with a `PosixSyntax` (or a `WindowsSyntax`), and calls `CommandResolver.Resolve`. A scenario that expects a usage error catches it there, and asserts on it. A scenario tried with several command lines, like the suggestions for misspelled options, resolves in a `[Theory]` through a private `Resolve(args)` method instead.
    - They assert on the `CommandBinding`: `Command.Type`, the values as typed, read with `GetOptionValues(name)` and `GetOperandValues(order)` from `CommandBindingExtensions`, and the `UnknownArguments`. A parameter that is not bound has `null` values, and a flag given without a value has a single `null` value.
    - Tests are named `WhenResolved_Then<Expectation>`.
  - Executor tests are named `CommandExecutor_Having<Scenario>_Tests`:
    - They implement `IAsyncLifetime`. `InitializeAsync` builds the metadata like the resolver tests, adding the views too, resolves the command line, and runs `CommandExecutor.ExecuteAsync` with a `new ValueConverter()` and a `TextWriterConsoleOutput` (over `TextWriter.Null`, unless the test checks what the views write). A scenario that expects an exception catches it there, and asserts on it.
    - The commands and views are created by `CommandFactoryStub` (plain `Activator.CreateInstance`), which keeps the created command and views for the assertions.
    - Tests are named `WhenExecuted_Then<Expectation>`.
  - Converter tests are named `ValueConverter_Having<Scenario>_Tests`. They take the `ParameterMetadata` of a private nested command class and call `ValueConverter.Convert`, through a private method of the class, in a `[Fact]` or a `[Theory]`. The tests are named `WhenConverted_Then<Expectation>`. A test of the current culture sets `CultureInfo.CurrentCulture` around the call and restores it in a `finally`, so it touches only its own thread. The times are checked by their UTC value and their `Kind`, which does not depend on the time zone of the machine.
  - Output tests are named `SystemConsoleOutput_Having<Scenario>_Tests`, `TextWriterConsoleOutput_Having<Scenario>_Tests` or `EnhancedConsole_Having<Scenario>_Tests`. The constructor writes, and the tests, named `WhenWritten_Then<Expectation>`, check what the writers received. The tests of an `EnhancedConsole` created without an output are named `WhenCreated_Then<Expectation>`. The tests of `SystemConsoleOutput` redirect `Console.Out` and `Console.Error` and set the console color, so they belong to `ProcessStateCollection`, and restore them in `Dispose`.
  - Application tests are named `Application_Having<Scenario>_Tests`. `InitializeAsync` builds the metadata like the resolver tests, creates an `Application` over a `CommandResolver`, a `CommandExecutor` with a `CommandFactoryStub`, and a `TextWriterConsoleOutput`, and runs `RunAsync`. The tests are named `WhenRun_Then<Expectation>`.
    - The output is over `StringWriter`s when the tests check what the application writes, and over `TextWriter.Null` otherwise.
    - `Environment.ExitCode` belongs to the whole process, so they all belong to `ProcessStateCollection`, which keeps them from running in parallel. They reset the exit code to 0 in `InitializeAsync` and in `DisposeAsync`.
    - The hint tests set `Application.Name` to `app` and register a private nested `[HelpCommand("help")]` class.
  - Help tests:
    - `HelpCommand_Having<Scenario>_Tests` run `help <command>` like the application tests, over the built-in help command (`LoadFromAssemblyContaining<MetadataContext>()`) and a private nested command, with a factory that gives the help command its constructor arguments. They find the line of each parameter in the output, by its name, and check what it shows. `help <name>` describes every enabled command of that name (`GetAllByName`), one usage each, and `help` lists a shared name once (grouped with `NameComparer`), with the description of each command. `TypeExtensions` is internal, so the names of the types are checked there. They belong to `ProcessStateCollection`, and the tests are named `WhenRun_Then<Expectation>`.
    - `CommandParameterInfo_Having<Scenario>_Tests` create a `CommandParameterInfo` from the `ParameterMetadata` of a private nested command, in the constructor, and check its properties. The tests are named `WhenCreated_Then<Expectation>`.
  - Setup tests are named `ApplicationBuilder_Having<Scenario>_Tests`, `CommandoServices_Having<Scenario>_Tests` or `BuiltContainer_Having<Scenario>_Tests`, with tests named `WhenBuilt_Then<Expectation>`, `WhenRun_Then<Expectation>` or `WhenDisposed_Then<Expectation>`:
    - `ApplicationBuilderStub` builds over `ContainerStub`, a minimal container that resolves only the registered services, picking the longest constructor it can satisfy. So a build or a run through it shows that the registrations are complete. The stub keeps the registrations and the container for the assertions, and can make the container fail (`ContainerException`), fail to create some services (`FailsToCreate`) or fail to dispose (`DisposeException`). The container counts its disposals (`DisposeCount`), and disposes nothing.
    - They register no command from the test assembly, which holds many: they use the built-in help command. The tests of an invalid command are the exception: they register the test assembly on purpose, since it holds commands declared with mistakes, and look for the mistake of their own command among those reported.
    - The tests that run the application belong to `ProcessStateCollection`, like the application tests. They give the builder a `TextWriterConsoleOutput` with `UseConsoleOutput` when they check what the application writes.
  - The tests reference only the core project, and test its public types: no assembly has an `InternalsVisibleTo` for them.
- **License**: MIT (`LICENSE`). Source and project files have no license header. Don't add one.

## Documentation

- [doc/code-conventions.md](doc/code-conventions.md): the C# conventions, imported at the end of this file.
- [doc/syntax.md](doc/syntax.md): the full command-line syntax rules.
- [doc/architecture.md](doc/architecture.md): the stages of a run (setup, syntax, resolution, execution, views, reporting), in a Mermaid diagram, and the extension points.
- [doc/how-to-use.md](doc/how-to-use.md), [doc/how-to-use-builder-approach.md](doc/how-to-use-builder-approach.md), [doc/how-to-use-di-approach.md](doc/how-to-use-di-approach.md): setting up an application, with the `ApplicationBuilder` of a setup package or with the application's own container.
- [doc/how-to-create-new-command.md](doc/how-to-create-new-command.md): writing a command.
- [doc/how-to-create-setup-component.md](doc/how-to-create-setup-component.md): writing a setup adapter for a DI container, on `ApplicationBuilderBase<TBuilder>`.

The docs describe the code as it is. A change to the public API, to the setup or to the behavior updates the doc that describes it, in the same commit. When a doc and the code disagree, trust the code and fix the doc.

## Changelog

`CHANGELOG.md` and `releasenotes.txt` are written for the users of the packages: the changelog is packed into each of them, and the release notes are shown on nuget.org. Record only what they need to know.

A change that affects the users gets an entry under `## Unreleased` at the top of `CHANGELOG.md`, in the same commit as the change: a change to the public API or to its behavior, a fix of a bug in a released version, a change to the target frameworks, to the package dependencies or to the license. Any other change gets no entry: refactoring, non-public code, tests, the demos, build, CI, documentation, code style.

Describe what the users see, not how it was done: `- [bugfix] Loading a missing file returns NotFound instead of throwing.`, not `- [bugfix] Added a check in the file loader.`

The users see only the difference between two releases. A change to something already in the `Unreleased` section updates its entry instead of adding one: fixing a feature that was not released yet is not a `[bugfix]`, and removing it deletes its entry.

An entry is a list item that starts with its tag:

- `[new]`: a new feature
- `[change]`: changed behavior, target frameworks, dependencies or license
- `[bugfix]`: a fix of a bug in a released version
- `[delete]`: a removed feature

A long entry continues on the next lines, indented with 2 spaces.

Don't rename the `Unreleased` section or edit `releasenotes.txt`: the `dotnet-lib-release` skill does both at release time.

@doc/code-conventions.md
