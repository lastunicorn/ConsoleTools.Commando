# ConsoleTools.Commando

## Unreleased

- [bugfix] A failed run exits with code 1 instead of 0, whether the UnhandledApplicationException
  handler handles the exception or not: Application.RunAsync sets Environment.ExitCode.
- [new] UnhandledApplicationExceptionEventArgs.ExitCode: the handler can choose the exit code of a
  failed run, 1 by default. It replaces the Environment.ExitCode set by the handler, so a handler
  that chose a code through Environment.ExitCode must set ExitCode instead.
- [change] Application.RunAsync returns the exit code (Task<int> instead of Task), so Main can be
  written as `return await application.RunAsync(args);`.
- [change] Usage errors are reported apart from bugs. An unknown command, a missing parameter, an
  invalid value, several matching commands, or help asked for a command that does not exist, is
  written to stderr without a stack trace, in Debug builds too, followed by a hint to the help
  command, like `Run 'app help price' for its parameters.` The run exits with code 2. These errors
  no longer reach the UnhandledApplicationException handler.
- [new] Application.UsageError event, with UsageErrorEventArgs (Exception, IsHandled, ExitCode), so
  that the application can report usage errors in its own words or choose another exit code.
- [new] CommandUsageException, the base class of UnknownCommandException, ParameterMissingException,
  InvalidParameterValueException, MultipleCommandsMatchException and CommandNotFoundException. Its
  CommandName is the command name typed on the command line.
- [change] ParameterMissingException and InvalidParameterValueException are public, with the data
  needed to build another message: ParameterNames, ParameterName and Value. InvalidParameterValueException
  moved from the Metadata namespace to the root one.
- [change] The constructor of Application takes the MetadataContext too, to find the help command.
  The setup packages resolve it from the container, which already holds it.
- [bugfix] An invalid item in a List<int> parameter, or a missing value for a list parameter, is
  reported as an invalid value instead of a FormatException or a NullReferenceException.
- [bugfix] A command factory that does not create the command throws InvalidOperationException
  instead of UnknownCommandException, and a command type that is not a command throws
  TypeIsNotCommandException: they are bugs, not usage errors.
- [change] A syntax only splits the command line into tokens: ICliSyntax.Tokenize returns a
  TokenizedCommandLine of WordToken, LiteralToken, OptionToken and ShortOptionsToken. The core
  decides which word is the command name and which token is the value of an option, from the
  parameters of each candidate command, the same way for every syntax.
- [delete] ICliSyntax.Parse, XCommand and XArgument, replaced by ICliSyntax.Tokenize and the tokens.
- [new] ICliSyntax.NameComparer compares the names typed on the command line, of commands and of
  options, with the declared ones. ICliSyntax.FormatName and FormatShortName write the names of the
  parameters in the help and in the usage errors, so the help shows `/value /v` with WindowsSyntax.
- [new] PosixSyntax, the default syntax: `--name`, `-n`, `-abc`, an inline value after `=` or `:`,
  and `--` to end the options. Names are case-sensitive. PosixSyntaxOptions chooses the separators
  and the case sensitivity.
- [new] WindowsSyntax: `/name`, an inline value after `:` or `=`, names compared without regard to
  case, and `/v` matching the name, then the short name. WindowsSyntaxOptions chooses the
  separators and the case sensitivity, and AcceptPosixForms accepts the POSIX forms too.
- [change] CliSyntax is obsolete, and is now the POSIX syntax: an argument starting with `/`, like
  an absolute path, is a word instead of an option. An application that wants `/name` uses
  WindowsSyntax, with AcceptPosixForms to keep `--name` too.
- [bugfix] A flag no longer takes the next word as its value: `copy --force notes.txt` sets the flag
  and the operand. `--force=false` still works, `--force false` no longer does. A `bool?` is a flag too.
- [bugfix] An option that is not a flag takes the next argument as its value, whatever it looks
  like: `--by -5`, `--value /home/me`, `--value --literal`.
- [bugfix] `--` ends the options: the flag before it no longer takes the operand after it
  (`--force -- notes.txt`), and an option waiting for a value before it gets none.
- [change] An option that needs a value and has none is a usage error, OptionValueMissingException
  (`Option '--value' needs a value.`), instead of running the command with a null value.
- [bugfix] The name of an option ends at the first separator, so a value may contain the other one:
  `--value=12:30`, `--value=C:\data`, `/path:C:\data`.
- [bugfix] The arguments are no longer trimmed: `--value "  padded  "` keeps its spaces.
- [new] In a group of short options, the first letter that takes a value takes the rest of the
  argument: `-n5`, `-fn5`, `-Dkey=value`. The last letter takes the inline value or the next argument.
- [change] A short option matches only a short name and a long option only a name: `--v` no longer
  sets the short name `v`, and `-x` no longer sets a parameter named `x`. `-value` is the short
  options v, a, l, u and e, as before.
- [new] A list option can be given several times, by its name or its short name, and gets the values
  of all of them: `-n a --name b,c` gives a, b and c.
- [change] A scalar option given several times with different values is a usage error,
  OptionRepeatedException, instead of the first value winning and the others being unknown. The same
  value given several times is accepted, as in `-vvv`.
- [change] A first word that names no command is the first operand of an anonymous command, when an
  anonymous command takes operands: `app notes.txt` reaches it. Otherwise it is still an unknown command.
- [change] The usage errors name the parameters as typed: `Mandatory parameter "--value" was not
  provided.`, `'abc' is not a valid value for '--value'.`. ParameterMissingException.ParameterNames
  and InvalidParameterValueException.ParameterName hold these names.
- [change] CommandCreatedEventArgs.UnusedArguments replaces UnusedOptions and UnusedOperands: the
  unused arguments as typed, in their order. An unknown option takes the word after it, and both are
  reported, as in `Unknown argument: --vlaue`.
- [bugfix] The help shows nothing for an option without a short name, instead of `-` followed by a
  NUL character.
- [change] CommandRouter takes the ICliSyntax and its Execute takes a TokenizedCommandLine. The help
  command takes the ICliSyntax too, and CommandParameterInfo takes it to fill the new CommandLineName
  and CommandLineShortName. The setup packages resolve it from the container, which already holds it.
- [new] CommandMetadataCollection.GetByName and GetAllByName take an optional name comparer.
- [new] ParameterMetadata.IsFlag, IsList and SetValues, which sets the values of all the occurrences.
- [new] The help option: `app price --help` or `app price -h` runs as `app help price`, and
  `app --help` as `app help`. With WindowsSyntax it is `/?`. It wins over every other mistake on the
  command line, so asking for the help no longer runs the command or reports a missing parameter. A
  command that declares a parameter with the same name or short name keeps it, as `-h` for `--host`.
  It needs an enabled help command, and is an unknown option otherwise.
- [new] ICliSyntax.HelpOptionName and HelpOptionShortName declare the help option of a syntax. They
  have default implementations returning none, so a custom syntax keeps compiling. PosixSyntaxOptions
  and WindowsSyntaxOptions choose them, or turn them off.
- [none] doc/syntax.md, which replaces doc/syntax.txt, describes the token rules of each syntax and
  the binding rules.
- [change] PosixSyntax, PosixSyntaxOptions, WindowsSyntax and WindowsSyntaxOptions moved from the
  ConsoleTools.Commando.Parsing package into ConsoleTools.Commando, in the
  DustInTheWind.ConsoleTools.Commando.Syntax namespace, next to ICliSyntax and the tokens. An
  application needs only the core package, and `using DustInTheWind.ConsoleTools.Commando.Syntax;`
  instead of `using DustInTheWind.ConsoleTools.Commando.Parsing;`.
- [change] ConsoleTools.Commando.Parsing is a compatibility package, to be retired. It holds only the
  obsolete CliSyntax, a PosixSyntax, in its DustInTheWind.ConsoleTools.Commando.Parsing namespace,
  for the setup packages that default to it.
- [none] CLAUDE.md and README.md describe the syntaxes in the core package. The syntax tests moved
  to Tests/Syntax, and the tests no longer reference the Parsing project.
- [none] The comment of the publish workflow describes the Parsing package as the compatibility
  package. The workflow still packs and publishes it.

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
