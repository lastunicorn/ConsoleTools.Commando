# ConsoleTools.Commando

## Unreleased

- [bugfix] An enum parameter takes only the names of the enum's values, case ignored, as the help
  lists them. A number, or names separated by commas, is a usage error, instead of reaching the
  command as a value the enum may not have: for `Session|Date`, `--group-by 5` and
  `--group-by session,date` are refused. A collection of an enum still takes `session,date` as two
  elements. An enum with a TypeConverter of its own is still converted by it, and a parameter that
  takes numbers can be given a converter of its own.
- [new] A [Flags] enum parameter takes several names separated by `|`, as the help writes them, and
  combines them: `--access "read|write"`.
- [new] IsPreferred, on the command attributes, chooses between commands of the same name that use
  every argument and each leave some optional parameters without a value, instead of failing with
  `Multiple commands match the provided parameters.` With a sessions command that has an optional
  --sessions, marked IsPreferred = true, and another one with an optional --sessions and an optional
  --date, `app sessions` runs the first. With none of them preferred, or several, it is still a
  usage error, and a command that gets a value for each of its parameters still runs first.

## v3.0.1

- [change] The package icon is olive, instead of navy.
- [bugfix] Of several commands with the same name, the one that uses every argument runs, so the
  options choose it. With a bars command that has a --data option, and another one that has --data
  and --output, `app bars --data x --output y` runs the second, instead of failing with
  `Multiple commands match the provided parameters.`, and `app bars --data x` still runs the first.
  A command without parameters no longer takes the command lines meant for a command of the same
  name that has some. Between two commands that use every argument, the one that gets a value for
  each of its parameters runs, as before.
- [bugfix] `app help <name>` describes every command of that name, each with its usage and its
  options, instead of the first one only, and `app help` lists the name once, with the description
  of each command.

## v3.0.0

- [change] The code of 3.0.0-beta, published as 3.0.0 by mistake, without the changes of 3.0.1. Use
  3.0.1 instead.

## v3.0.0-beta

- [change] The package has a new icon: a C around a gold prompt chevron, on navy.

## v3.0.0-alpha.5

- [delete] The ConsoleTools.Commando.Parsing package is retired: 3.0.0-alpha.4 is its last version.
  Replace its obsolete CliSyntax with PosixSyntax, from the ConsoleTools.Commando package, in the
  DustInTheWind.ConsoleTools.Commando.Syntax namespace.
- [change] The commands are checked when the application is built. A mistake throws a
  CommandDeclarationException that lists all of them: two parameters with the same name or short
  name, two operands with the same Order, an operand without an Order, a property with both a
  NamedParameter and an AnonymousParameter, a class that implements IConsoleCommand<T> twice, or
  two HelpCommand classes. Before, such a parameter was never set, or a command line matched two
  commands.
- [bugfix] A HelpCommand class of the application replaces the built-in help command, instead of
  running next to it.
- [bugfix] A view is found when it implements another generic interface too, and it can implement
  IView<T> for several view models. It is no longer used for the type argument of another generic
  interface, like IEquatable<T>.
- [bugfix] A generic class definition, like a TableView<T> that is not abstract, is no longer taken
  for a view or a command, which the container could not create.
- [bugfix] Registering an assembly twice loads its commands once, instead of making each of them
  match a command line twice.
- [new] CommandResolver, in the DustInTheWind.ConsoleTools.Commando.Resolution namespace, finds the
  command that a command line runs without creating it: Resolve returns a CommandBinding with the
  command, the values given to its parameters, as typed, and the unknown arguments, or throws the
  usage error. CommandExecutor, in the DustInTheWind.ConsoleTools.Commando.Execution namespace, runs
  the command of a CommandBinding: it creates the command, sets its parameters, executes it,
  displays its views and returns its view model. ValueConverter, in the
  DustInTheWind.ConsoleTools.Commando.Conversion namespace, converts the values.
- [delete] CommandRouter, its CommandCreated event and CommandCreatedEventArgs are removed:
  CommandResolver and CommandExecutor replace them, and the Application constructor takes both.
  MethodInfoExtensions, ParameterMetadata.SetValue and ParameterMetadata.SetValues are removed too.
- [bugfix] An empty command line with no enabled help command runs the anonymous command, or is a
  usage error (exit code 2) when none can run, instead of failing with an ArgumentNullException
  (exit code 1). A disabled help command no longer runs for an empty command line.
- [bugfix] An exception thrown by a command or by a view reaches the HandleExceptions handler as it
  was thrown, with its own type and stack trace. It is no longer wrapped in a
  TargetInvocationException, then in an exception whose message starts with "Command execution
  error.", which was also the message written in Release builds.
- [bugfix] A command that returns null as its view model displays nothing, instead of failing with a
  NullReferenceException.
- [new] HandleUnknownArguments on the builder, or Application.UnknownArgumentHandling, chooses what
  to do with the arguments that no parameter of the command uses: Warn, the default, writes a
  warning for each one and runs the command, as before. Error makes them a usage error, an
  UnknownArgumentException, and the command does not run. It suggests the option that was probably
  meant: `Unknown argument: --vlaue. Did you mean --value?`. Ignore runs the command and reports
  nothing. CommandBinding.Suggestion gives the same suggestion to the users of CommandResolver.
- [change] The values of the command line are read in the invariant culture, so that a command line
  means the same on every machine: `--price 1.5`, `--date 2026-01-15`. Before, they were read in the
  current culture of the machine, where `1.5` could be invalid. UseParsingCulture on the builder
  chooses another culture: `UseParsingCulture(CultureInfo.CurrentCulture)` gives the old behavior
  back. With your own container, register a ValueConverter created with ValueConverterOptions. The
  help of all the commands shows the parsing culture only when it is not the invariant one, instead
  of always showing the current culture.
- [change] A DateTime given with an offset, like `2026-01-05T10:28:00Z` or `+02:00`, is converted
  to UTC, with the Utc kind, instead of to the local time of the machine. A DateTime without an
  offset is kept as typed, as before. A DateTimeOffset given without an offset is taken as UTC,
  instead of with the offset of the machine.
- [new] A parameter can be a collection of any element type: an array, a List<T>, a HashSet<T>, or
  one of their interfaces, like IEnumerable<T>, IReadOnlyList<T> or ISet<T>, not only List<string>
  and List<int>. Each element is converted like a single value: `--prices 1.5;2` fills a
  List<decimal>, `--days 2026-01-15,2026-01-16` a DateOnly[]. An element that cannot be converted
  is named alone: `'x' is not a valid value for '--ids'.`, instead of the whole value `1,x`. The
  help names a collection by the type of its elements, like `list-of-real` for a List<decimal>,
  `list-of-date` or `list-of-(Long|Short)`, and no longer calls `list-of-texts` a type that cannot
  be converted, like a class derived from List<string>.
- [new] IValueConverter, in the DustInTheWind.ConsoleTools.Commando.Conversion namespace, converts
  the values of a type that Commando cannot convert by itself, or in a way of its own. Register it
  for a type with AddValueConverter on the builder, or as a function:
  `AddValueConverter((value, culture) => Money.Parse(value, culture))`. It also converts the
  nullable form of its type and the elements of the collections of it, and replaces the built-in
  conversion of the type. Give one to a single parameter with
  `[NamedParameter("size", Converter = typeof(SizeConverter))]`. An exception thrown by the
  converter makes the value invalid, a usage error.
- [change] The warnings about the unknown arguments, and the errors that are not usage errors, like
  an exception thrown by a command or a failure while building the application, are written to
  stderr instead of stdout, like the usage errors. So `app > out.txt` still shows them, and the next
  program of a pipe never reads them as data.
- [new] IConsoleOutput, in the DustInTheWind.ConsoleTools.Commando.Output namespace, is the output
  to which Commando writes its errors and warnings, the help, and the views derived from
  ViewBase<TViewModel>: its Out and Error streams write text in a color. SystemConsoleOutput, the
  default, writes to the console of the process. TextWriterConsoleOutput writes to text writers,
  without colors, to capture everything the application writes in a test. UseConsoleOutput on the
  builder chooses it. The Application and CommandExecutor constructors take it, and
  EnhancedConsole.ConsoleOutput holds the one of a view, set before it displays its view model.
- [change] WriteError and WriteWarning of ViewBase<TViewModel>, from EnhancedConsole, write to
  stderr instead of stdout.
- [new] IHasExitCode: a view model that implements it chooses the exit code of a successful run,
  read once the views have displayed it, like 1 for a search that found nothing. A command that
  implements IConsoleCommand is its own view model, so it can implement it too. A command no longer
  has to set Environment.ExitCode, which still counts when the view model does not implement it.
- [change] Application.RunAsync sets Environment.ExitCode to 0 when a run starts. A successful run no
  longer returns the exit code left by a previous run in the same process, like a failed one, or
  set before RunAsync was called. Set it from the Starting event, or have the view model implement
  IHasExitCode, instead.
- [change] ICommandFactory is in the DustInTheWind.ConsoleTools.Commando.Execution namespace,
  instead of DustInTheWind.ConsoleTools.Commando.Routing, which is removed. Its Create method is
  renamed CreateCommand, like CreateView.
- [change] CommandKind.WithResult and CommandKind.WithoutResult are renamed WithViewModel and
  WithoutViewModel.
- [new] UseSyntax(Type) chooses the syntax by a type known only at run time, like one read from
  the configuration. The container creates it once, as with UseSyntax<TSyntax>().
- [new] RegisterCommandsFromAssemblyContaining<T>() registers the commands and views of the
  assembly that contains T.
- [delete] UseCommandParser(Type), obsolete since 3.0.0-alpha.4, is removed. UseSyntax(Type)
  replaces it, or `UseSyntax<TSyntax>()` and `UseSyntax(new WindowsSyntax())`.
- [bugfix] The builder's RunAsync disposes the dependency injection container when the run ends,
  whether it succeeded or failed, so the disposable services that the container created, like
  files or connections, are disposed. A failure while disposing it reaches the HandleExceptions
  handler. The run then keeps its exit code when it is not 0, and exits with code 1 otherwise.
- [new] The application builder is IAsyncDisposable. After Build(), dispose it once the
  application has run, to dispose the container: `await using ApplicationBuilder builder = ...`.
- [change] For the authors of a setup package: BuildContainer returns a BuiltContainer, made of a
  function that resolves a service and one that disposes the container, instead of a
  Func<Type, object>: `new BuiltContainer(x => serviceProvider.GetRequiredService(x),
  serviceProvider.DisposeAsync)`. The container must not dispose the Instance of a
  ServiceRegistration, which belongs to whoever gave it.
- [change] The help names the type of a parameter in words instead of by its .NET name: a decimal
  is `real`, like a float or a double, a byte or an sbyte is `integer`, a DateOnly is `date`, a
  TimeOnly `time`, a DateTime `date-time`, a DateTimeOffset `date-time-with-offset`, a TimeSpan
  `duration`, an Encoding `encoding` and a Guid `guid`. An enum is named by its values, like
  `Long|Short`.
- [new] ValueName, on NamedParameter and AnonymousParameter, is shown by the help as written,
  instead of the type of the parameter: `[NamedParameter("date", ValueName = "yyyy-MM-dd")]` shows
  `yyyy-MM-dd` instead of `date`. For a collection, it names the whole value, like
  `ValueName = "yyyy-MM-dd,..."`.
- [new] DefaultValueText, on NamedParameter and AnonymousParameter, is shown by the help at the
  end of the description of an optional parameter: `DefaultValueText = "all sessions"` shows
  `(default: all sessions)`, so the description no longer has to say it. A DefaultValueText on a
  mandatory parameter is a mistake reported by the CommandDeclarationException.

## v3.0.0-alpha.4

- [new] ApplicationBuilderBase<TBuilder>, in the DustInTheWind.ConsoleTools.Commando.Setup namespace:
  the base class of the ApplicationBuilder of the setup packages. It has RegisterCommandsFrom...,
  UseSyntax, HandleExceptions, HandleUsageErrors, Build and RunAsync. A setup package derives its
  ApplicationBuilder from it and implements BuildContainer, which registers a list of
  ServiceRegistration in its container. A builder builds a single application: a second Build
  throws InvalidOperationException.
- [new] CommandoServices.CreateRegistrations gives the same list of services to the setups that
  register Commando into an existing container, like RegisterCommando and AddCommando.
- [new] UseSyntax chooses the syntax by instance, with its options:
  `UseSyntax(new WindowsSyntax(new WindowsSyntaxOptions { AcceptPosixForms = true }))`.
  UseSyntax<TSyntax>() lets the container create it. The syntax is created once, and the
  application and the help command share it. UseCommandParser(Type) is kept, obsolete.
- [new] HandleUsageErrors sets the handler of the Application.UsageError event from the builder.
- [new] The builder's RunAsync builds the application and runs it:
  `return await ApplicationBuilder.Create().RegisterCommandsFrom(...).RunAsync(args);`. A failure
  while building it, like a service of the application that throws, reaches the HandleExceptions
  handler and exits with code 1, instead of escaping from Main.

## v3.0.0-alpha.3

- [change] Application.RunAsync returns the exit code (Task<int> instead of Task), so Main can be
  written as `return await application.RunAsync(args);`.
- [bugfix] A failed run exits with code 1 instead of 0, whether the UnhandledApplicationException
  handler handles the exception or not: Application.RunAsync sets Environment.ExitCode.
- [new] UnhandledApplicationExceptionEventArgs.ExitCode: the handler can choose the exit code of a
  failed run, 1 by default. A handler that chose it through Environment.ExitCode must set ExitCode
  instead.
- [change] Usage errors are reported apart from bugs: an unknown command, a missing parameter or an
  invalid value is written to stderr, without a stack trace, followed by a hint like
  `Run 'app help price' for its parameters.`, and the run exits with code 2. These errors no longer
  reach the UnhandledApplicationException handler.
- [new] Application.UsageError event, so that the application can report the usage errors in its
  own words or choose another exit code.
- [new] CommandUsageException, the base class of the usage errors, with the CommandName typed on the
  command line. ParameterMissingException and InvalidParameterValueException are public, with the
  names and the value needed to build another message.
- [change] The usage errors name the parameters as they are typed on the command line, like
  `Mandatory parameter "--value" was not provided.`
- [new] PosixSyntax, the default syntax: `--name`, `-n`, `-abc`, an inline value after `=` or `:`,
  and `--` to end the options. Names are case-sensitive. It is in the ConsoleTools.Commando package,
  in the DustInTheWind.ConsoleTools.Commando.Syntax namespace, like WindowsSyntax.
- [new] WindowsSyntax: `/name`, an inline value after `:` or `=`, names compared without regard to
  case, and `/v` matching a name or a short name. The help and the usage errors write the
  parameters as `/value`.
- [new] PosixSyntaxOptions and WindowsSyntaxOptions choose the separators, the case sensitivity and
  the help option. WindowsSyntaxOptions.AcceptPosixForms accepts `--name` and `-n` too.
- [change] CliSyntax is obsolete, and is now the POSIX syntax: an argument starting with `/`, like
  an absolute path, is no longer an option. Use WindowsSyntax for `/name`. The
  ConsoleTools.Commando.Parsing package, which holds CliSyntax, is no longer needed and will be
  retired.
- [bugfix] A flag (`bool` or `bool?`) no longer takes the next word as its value:
  `copy --force notes.txt` sets the flag and the operand. `--force=false` still works,
  `--force false` no longer does.
- [bugfix] An option that is not a flag takes the next argument as its value, whatever it looks
  like: `--by -5`, `--value /home/me`.
- [bugfix] `--` ends the options: `--force -- notes.txt` sets the flag and the operand.
- [bugfix] A value may contain the other separator: `--value=12:30`, `--value=C:\data`,
  `/path:C:\data`.
- [bugfix] The arguments are no longer trimmed: `--value "  padded  "` keeps its spaces.
- [bugfix] An invalid item in a List<int> parameter, or a missing value for a list parameter, is
  reported as an invalid value instead of a FormatException or a NullReferenceException.
- [new] In a group of short options, a letter that takes a value takes the rest of the argument:
  `-n5`, `-fn5`, `-Dkey=value`.
- [new] A list option can be given several times and gets all the values: `-n a --name b,c` gives
  a, b and c.
- [change] An option given without its value is a usage error, OptionValueMissingException, instead
  of running the command with a null value.
- [change] A scalar option given several times with different values is a usage error,
  OptionRepeatedException, instead of the first value winning. The same value given several times
  is accepted, as in `-vvv`.
- [change] A short option matches only a short name, and a long option only a name: `--v` no longer
  sets the short name `v`, and `-x` no longer sets a parameter named `x`.
- [change] A first word that names no command is the first operand of an anonymous command, when an
  anonymous command takes operands: `app notes.txt` reaches it.
- [change] CommandCreatedEventArgs.UnusedArguments replaces UnusedOptions and UnusedOperands: the
  unused arguments as typed, in their order. An unknown option is reported with the word after it.
- [new] The help option: `app price --help` or `app price -h` runs as `app help price`, and
  `app --help` as `app help`. With WindowsSyntax it is `/?`. Asking for the help no longer runs the
  command or reports a missing parameter. A command that declares a parameter with the same name or
  short name keeps it, as `-h` for `--host`. It needs an enabled help command.
- [bugfix] The help shows nothing for an option without a short name, instead of `-` followed by a
  NUL character.
- [change] A syntax only splits the command line into tokens: ICliSyntax.Tokenize returns a
  TokenizedCommandLine of WordToken, LiteralToken, OptionToken and ShortOptionsToken, and the core
  binds them to the parameters. ICliSyntax.NameComparer compares the command and option names, and
  FormatName and FormatShortName write them. HelpOptionName and HelpOptionShortName declare the help
  option, and return none by default.
- [delete] ICliSyntax.Parse, XCommand and XArgument, replaced by ICliSyntax.Tokenize and the tokens.
- [change] New constructor parameters: Application takes the MetadataContext, and CommandRouter,
  HelpCommand and CommandParameterInfo take the ICliSyntax. CommandRouter.Execute takes a
  TokenizedCommandLine. The setup packages resolve them from the container.
- [bugfix] A command factory that does not create the command throws InvalidOperationException
  instead of UnknownCommandException, and a command type that is not a command throws
  TypeIsNotCommandException: they are reported as bugs, not as usage errors.
- [new] CommandParameterInfo.CommandLineName and CommandLineShortName, ParameterMetadata.IsFlag,
  IsList and SetValues, and an optional name comparer for CommandMetadataCollection.GetByName and
  GetAllByName.

## v3.0.0-alpha.2

- [none] The ConsoleTools.Commando.Setup.Microsoft package moved to its own repository:
  https://github.com/lastunicorn/consoletools-commando-setup-microsoft
- [none] The ConsoleTools.Commando.Setup.Autofac package moved to its own repository:
  https://github.com/lastunicorn/consoletools-commando-setup-autofac
- [none] The ConsoleTools.Commando.Setup.Ninject package moved to its own repository:
  https://github.com/lastunicorn/consoletools-commando-setup-ninject
- [change] Targets .NET 8.0 instead of .NET 6.0.
- [change] Licensed under MIT instead of GPL v3. The source files no longer carry the GPL header.
- [none] The changelog moved from doc/changelog.txt to CHANGELOG.md.
- [none] All text files use LF line endings on every OS (.gitattributes).
- [none] Replaced .gitignore with the shared template.
- [none] Added .editorconfig with the code style settings.
- [none] Added global.json: the repository builds with the .NET 10 SDK.
- [none] The package versions are managed centrally, in Directory.Packages.props.
- [delete] ObjectFrozenException is no longer serializable: removed its serialization constructor,
  obsolete since .NET 8.
- [none] Reformatted the C# files with tabs, as .editorconfig asks.
- [none] The packages also contain CHANGELOG.md, and their release notes come from releasenotes.txt.
- [none] The packages show the repository README instead of their own outdated copy.
- [none] The packages include SourceLink information, so a debugger can step into the library code.
  A build no longer creates the packages: they are created by dotnet pack.
- [none] New package tags: consoletools, commando, console, cli, command-line, mvvm (or parsing),
  csharp.
- [none] The tests use xUnit v3.
- [none] Replaced the Rider settings with the shared ConsoleTools.Commando.sln.DotSettings.
- [none] Added doc/code-conventions.md with the C# conventions.
- [none] The build workflow comes from the shared template: it runs on every push to master, no longer
  on pull requests, with read-only permissions.
- [none] The packages are published to nuget.org by a GitHub workflow when a version tag is pushed,
  like v3.0.0 or v3.0.0-alpha.2, together with their symbol packages (.snupkg).
- [none] Removed the msbuild release project and the files that held the version (doc/readme.txt,
  doc/version-management.md): the version comes from the tag.
- [none] Rewrote CLAUDE.md from the shared template. It imports doc/code-conventions.md.
- [none] The product name is ConsoleTools.Commando, like the package ID, instead of
  ConsoleTools Commando.
- [none] Rewrote README.md from the shared template: badges, installation through the setup
  packages, runtime requirements, features, quick start, demo projects and license.
- [none] The default branch is master instead of main, like in the setup repositories.

## v3.0.0-alpha

- [bugfix] When several commands have the same name, the "unknown argument" warnings listed
  arguments that were used by the executed command.
- [change] MultipleCommandsMatchException is now public.
- [change] BREAKING - Renamed the types used by custom parsers and custom DI setups
  (namespaces are relative to `DustInTheWind.ConsoleTools.Commando`):
  - `ICommandParser` -> `Syntax.ICliSyntax`
  - `RequestModel.CommandRequest` -> `Syntax.XCommand`
  - `RequestModel.CommandArgument` -> `Syntax.XArgument`
  - `Parsing.CommandParser` -> `Parsing.CliSyntax`
  - `ICommandFactory` -> `Routing.ICommandFactory`
  - `CommandRouter` -> `Routing.CommandRouter`
  - `MetadataModel.ExecutionContext` -> `Metadata.MetadataContext`
  - `MetadataModel` (other types) -> `Metadata`
  - `CommandMetadata.Parameters` -> `CommandMetadata.EnumerateParameters()`
  - `CommandCreatedEventArgs.UnusedOptions` is now a `List<XArgument>`.

  Commands, views, attributes and the ApplicationBuilder setup are not affected.

## v2.1.0

- [new] Added more helper setup methods for registering commands.
- [new] Added the IsMandatory property for parameters. It replaces IsOptional, now obsolete.
- [new] Help command - limited the display width to 80 chars.
- [new] Help command - displays the underlying type for `Nullable<T>` parameters.
- [change] Upgrade the usage of ConsoleTools.Controls to 1.2.0

## v2.0.0

- [change] Allow '=' and ':' as name-value separators.
- [change] Used only '--' for parameter names.
- [new] Added a Ninject configuration helper package.
- [new] Added support for anonymous commands (command without a verb).
- [new] Added base classes for commands and views.
- [new] Changed the attributes for commands and parameters.
- [new] Extracted the parsing logic into a different package.
- [new] Added support for parameter of type Encoding.
- [new] Added Starting and Ended events for the Application.
- [new] Added support for multiple command with same name.

## v1.5.0

- [new] Improved the information displayed by the help command.

## v1.4.0

- [new] Added in the more details about the command being executed in the CommandCreated event.

## v1.3.0

- [bugfix] Removed the "velo" references from the "help" information.

## v1.2.0

- unreleased version

## v1.1.0

- unreleased version

## v1.0.0

- [new] Added the Arguments class to parse the command line arguments.
- [new] Added commands, command parameters and the binding mechanism.
- [new] Added the views mechansim.
- developped under the VeloCity project.
- unreleased version
