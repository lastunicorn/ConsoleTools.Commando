# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

ConsoleTools.Commando is an MVVM presentation-layer framework for building CLI apps in .NET, shipped as NuGet packages (`ConsoleTools.Commando`, `ConsoleTools.Commando.Parsing`, `ConsoleTools.Commando.Setup.{Autofac,Ninject}`). Assembly names and root namespaces are prefixed with `DustInTheWind.` (e.g. `DustInTheWind.ConsoleTools.Commando.Routing`), but package IDs are not.

The Microsoft Dependency Injection adapter, `ConsoleTools.Commando.Setup.Microsoft`, moved to its own repository: https://github.com/lastunicorn/consoletools-commando-setup-microsoft. It references `ConsoleTools.Commando` and `ConsoleTools.Commando.Parsing` as NuGet packages.

All code lives under `sources/`. The library projects target `net6.0`. The tests and demo apps target `net8.0`.

## Commands

Run these from the repo root:

```bash
dotnet build sources/ConsoleTools.Commando.sln
dotnet test sources/ConsoleTools.Commando.sln
dotnet test sources/ConsoleTools.Commando.Tests/ConsoleTools.Commando.Tests.csproj --filter "FullyQualifiedName~CommandParser_HavingTwoFlags_Tests"
dotnet run --project sources/ConsoleTools.Commando.Demo.Autofac.Builder -- help
```

- Library projects set `GeneratePackageOnBuild=true`, so every build also writes `.nupkg` files to `bin/`.
- CI (`.github/workflows/netframework.yml`) runs restore, then a Release build, then tests on `windows-latest`.
- Release: on Windows, run `msbuild release/ConsoleTools.Commando.proj` from a VS Developer Command Prompt. It collects the packages into `release/output/`. Keep the version the same in three places: `release/ConsoleTools.Commando.proj`, `doc/readme.txt` and `doc/changelog.txt` (see `release/README.md`).

## Architecture

### Request pipeline

`Application.RunAsync(string[] args)` drives this pipeline:

1. **Syntax (`ICliSyntax` → `XCommand`)**: `CliSyntax` (in the `Parsing` project) turns `args` into an `XCommand`. That holds `Name` (the verb), `Action` (a sub-verb) and an ordered list of `XArgument(name, value)`. Named arguments are options or flags. Unnamed arguments are operands. The core library defines only the `Syntax/` contract, so the parser can be replaced (`ApplicationBuilder.UseCommandParser`).
   - Token rules (`ChunkAnalysis`, `ArgumentEnumerator`):
     - `--long`, `/long` and `-s` start a named argument. `-abc` expands into collapsed short flags.
     - A value can follow the name after `:`, `=` or a space.
     - A bare `--` makes every following token an operand.
     - The first unnamed token becomes `XCommand.Name` and the second becomes `Action`.
   - `doc/syntax.txt` gives the full syntax rules.
2. **Metadata (`Metadata/`)**:
   - At setup, `MetadataContext` scans assemblies by reflection. A type is a command if it is a non-abstract class implementing `IConsoleCommand` (`CommandKind.WithoutResult`) or `IConsoleCommand<T>` (`CommandKind.WithResult`). A type is a view if it implements `IView<T>`.
   - The Commando assembly is always loaded, so the built-in `Commands/Help/HelpCommand` is always registered.
   - The context is `Freeze()`d when the app is built. Any later load or change throws `ObjectFrozenException`.
3. **Analysis (`Analysis/`)**: `RequestAnalysis` checks every `CommandMetadata` against the `XCommand`.
   - Each command gets a `CommandMatch`. A name or action mismatch means no match. Otherwise each parameter gets a `ParameterMatch`, which pops arguments out of a shared `UnusedArguments` pool:
     - named parameters match by `Name`, then by `ShortName`;
     - anonymous parameters match by 1-based `Order` among the unnamed arguments.
   - Resolution order:
     1. exactly one full match wins;
     2. otherwise exactly one partial match (only optional parameters unmatched) wins;
     3. otherwise a name-only match throws `ParameterMissingException`;
     4. several candidates throw `MultipleCommandsMatchException`;
     5. no candidate throws `UnknownCommandException`.
   - An empty `XCommand` is routed to the help command.
4. **Routing (`Routing/CommandRouter`)**:
   - The router creates the command through `ICommandFactory`, which resolves it from the DI container.
   - It sets the matched properties through `ParameterMetadata.SetValue`. That converts the string with a `TypeConverter`, with special handling for `Encoding` and lists.
   - It then raises `CommandCreated`. `Application` uses this event to warn about leftover arguments.
   - Finally it calls `Execute()`. For `IConsoleCommand<T>` it calls `Execute()` by reflection, because the type argument is unknown at compile time.
5. **Views**:
   - The `IConsoleCommand<T>` result (the view model) goes to every `IView<T>` whose type argument is exactly that view model type. `ViewMetadata.IsViewFor` ignores inheritance.
   - For a non-generic `IConsoleCommand`, the command object itself is passed as the view model.
   - `ViewBase<T>` extends `EnhancedConsole`, which provides the console output helpers.

### Declaring commands

- Command attributes (all derive from `CommandAttribute`):
  - `[NamedCommand("name", Action = ..., Description = ...)]`
  - `[AnonymousCommand]`
  - `[HelpCommand("help")]` replaces the built-in help command.
  - `[CommandOrder]` sets the order separately.
- Parameter attributes (both derive from `CommandParameterAttribute`):
  - `[NamedParameter("name", ShortName = 'n')]`
  - `[AnonymousParameter(Order = 1, DisplayName = ...)]`
- `IsMandatory` defaults to `true`. `IsOptional` is obsolete but still honored when `IsMandatory` is not set explicitly.

### Setup packages

Each DI adapter (Autofac, Ninject) has the same three pieces:

- `ApplicationBuilder`: the preferred fluent setup, `ApplicationBuilder.Create().RegisterCommandsFrom(...).Build()`.
- A legacy extension method, `RegisterCommando`: in `DependencyContainerSetup` for Autofac, in `DependencyInjectionSetup` for Ninject.
- A container-specific `CommandFactory`.

The two adapters are near-copies. Any change to registration or setup must be made in both, and in the Microsoft adapter in its own repository. There are four demo projects: one per container × setup approach (Builder or DependencyInjection). They contain duplicated `Default`/`Dummy`/`ReadFile` sample commands.

## Conventions

- **Tests**: tests use xUnit with FluentAssertions. So far they cover only the parser (`Tests/Parsing`).
  - Each scenario is its own class, named `CommandParser_Having<Scenario>_Tests`. The constructor parses the args, and the `[Fact]`s are named `WhenParsed_Then<Expectation>`.
  - `Parsing` exposes its internals to the test assembly through `InternalsVisibleTo`.
- **License headers**: files in `ConsoleTools.Commando` and `ConsoleTools.Commando.Parsing` have no GPL license header. The headers were removed on purpose (commit 34ff129). The Setup, Demo and Tests projects still have them.
- **Docs**: the Markdown docs in `doc/` predate several renames. They still use the old names `ICommand`, `ICommandParser`, `CommandRequest` and `DefaultCommandAttribute`. The current names are `IConsoleCommand`/`IConsoleCommand<T>`, `ICliSyntax`, `XCommand` and `AnonymousCommandAttribute`. Trust the code over the docs.
- **Changelog**: release notes go in `doc/changelog.txt`, using `[feature]`/`[bugfix]`/`[syntax]`/`[misc]` tags.
