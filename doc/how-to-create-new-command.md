# How to create a new command?

A command is a class, and its parameters are properties. For each run, Commando creates the command through the
dependency injection container, sets its parameters from the command line, and runs it. A command that returns a view
model has it displayed by its views.

## 1) Create the class

A command implements one of two interfaces:

- `IConsoleCommand`, with `Task Execute()`;
- `IConsoleCommand<TViewModel>`, with `Task<TViewModel> Execute()`, when it returns a view model for its views.

```c#
[NamedCommand("read", Description = "Display the content of a text file.")]
internal class ReadFileCommand : IConsoleCommand<ReadFileViewModel>
{
    private readonly IFileReader fileReader;

    [AnonymousParameter(Order = 1, DisplayName = "file path", Description = "The path to the file that should be displayed.")]
    public string FilePath { get; set; }

    [NamedParameter("encoding", ShortName = 'e', IsMandatory = false, Description = "The text encoding to be used when reading the file.")]
    public Encoding Encoding { get; set; }

    public ReadFileCommand(IFileReader fileReader)
    {
        this.fileReader = fileReader;
    }

    public Task<ReadFileViewModel> Execute()
    {
        ReadFileViewModel viewModel = new()
        {
            FilePath = FilePath,
            Content = fileReader.Read(FilePath, Encoding)
        };

        return Task.FromResult(viewModel);
    }
}
```

- The class may be `internal`. It must not be abstract, nor a generic class definition like `ListCommand<T>`: derive
  a class from it instead.
- It is found in the assemblies given to the setup, like `RegisterCommandsFrom(...)`.
- The container creates it, so its constructor can take services, registered with `ConfigureServices`.

## 2) Name the command

A command attribute names the command and describes it.

### `NamedCommand`

```c#
[NamedCommand("read", Description = "Display the content of a text file.")]
```

The command runs when the command line starts with its name: `app read notes.txt`. The name is compared the way the
syntax compares names: case-sensitive with the POSIX syntax, the default, and case-insensitive with the Windows syntax.

Several commands can have the same name. The one that uses every argument runs, so the options choose it: with a
`bars` command that has a `--data` option, and another one that has `--data` and `--output`, `app bars --data x` runs
the first, since the second gets no `--output`, and `app bars --data x --output y` runs the second, since the first
does not use `--output y`. When both use every argument, the one that gets a value for each of its parameters runs.
When both leave some optional parameters without a value, the one marked with `IsPreferred = true` runs: with a
`sessions` command that has an optional `--sessions`, and another one that has an optional `--sessions` and an optional
`--date`, `app sessions` runs the one that is preferred. When that does not tell them apart either, because none of
them is preferred, or both are, the command line is a usage error:
`Multiple commands match the provided parameters.` [Matching a command](syntax.md#matching-a-command) gives the rules.
`app help bars` describes both commands, each with its usage and its options.

### `AnonymousCommand`

```c#
[AnonymousCommand(Description = "Default command to be executed when no command name is specified.")]
```

An anonymous command has no name. It runs when the command line starts with an option (`app --text hello`) or with
`--`. It also runs when it starts with a word that names no command: then the word is its first operand
(`app notes.txt`), if it has an operand with `Order = 1`. And it runs for an empty command line when there is no help
command. A class with no command attribute is an anonymous command too.

### `HelpCommand`

```c#
[HelpCommand("help", Description = "Display more details about the available commands.")]
```

The help command runs for an empty command line and for the help option (`app price --help`), and the usage errors
point to it. Commando has a built-in one, `help`. A class of the application with this attribute replaces it. Only one
class can have it.

### The other settings

- `Description`: shown by the `help` command.
- `Enabled = false`: the command does not run, and the help does not show it.
- `IsPreferred = true`: the command runs when the command line matches it and other commands equally well, each of
  them using every argument and leaving some optional parameters without a value.
- `[CommandOrder(10)]`, a separate attribute: the position of the command in the help.

## 3) Add the parameters

A property with a parameter attribute is a parameter. Commando sets it before running the command.

### `NamedParameter`: an option

```c#
[NamedParameter("encoding", ShortName = 'e', IsMandatory = false, Description = "The text encoding to be used when reading the file.")]
public Encoding Encoding { get; set; }
```

With the POSIX syntax, the user writes `--encoding utf-8`, `--encoding=utf-8` or `-e utf-8`. With the Windows syntax,
`/encoding:utf-8` or `/e:utf-8`. The short name is optional.

### `AnonymousParameter`: an operand

```c#
[AnonymousParameter(Order = 1, DisplayName = "file path", Description = "The path to the file that should be displayed.")]
public string FilePath { get; set; }
```

An operand is a value without a name. `Order` is its position among the operands, starting at 1. It is mandatory, and
two operands of a command cannot have the same one. `DisplayName` names it in the help and in the error messages.

### Mandatory or optional

A parameter is mandatory unless it sets `IsMandatory = false`. A mandatory parameter that is missing is a usage error:
the command does not run. `IsOptional` is obsolete, replaced by `IsMandatory`.

### The values

The value typed by the user is converted to the type of the property, in the invariant culture, so that a command
line means the same on every machine: `--price 1.5`, `--date 2026-01-15`. The application can choose another culture
with `UseParsingCulture`.

- the types that have a `TypeConverter`, like `string`, the numbers, `char`, `DateOnly` and `TimeSpan`;
- an enum, by the name of one of its values, case ignored: `--side short`. A number is an invalid value. A `[Flags]`
  enum takes several names separated by `|`, quoted for the shell: `--access "read|write"`;
- `DateTime`: a time with an offset, like `2026-01-05T10:28:00Z`, is converted to UTC, with the `Utc` kind, and a time
  without one is kept as typed, with the `Unspecified` kind. `DateTimeOffset`: a time without an offset is taken as
  UTC;
- a nullable type, like `int?`, as its underlying type, and an empty value, `--count=`, as `null`;
- `Encoding`, by its name, like `utf-8`;
- `bool` and `bool?`: a flag. `--force` alone sets it to `true`, and `--force=false` sets it to `false`. A flag never
  takes the next argument as its value;
- a collection of any element type: an array, a `List<T>`, a `HashSet<T>`, or one of their interfaces, like
  `IEnumerable<T>`, `IReadOnlyList<T>` or `ISet<T>`. The option can be given several times, and a value can hold
  several elements separated by `,` or `;`: `-n a --name b,c` gives `a`, `b` and `c`. Each element is converted like
  a single value, so `--prices 1.5;2` fills a `List<decimal>`. The help names it by its elements, like
  `list-of-texts`.

A value that cannot be converted is a usage error. An argument that matches no parameter is reported as a warning, and
the command still runs, unless the application handles the unknown arguments as an error, with
`HandleUnknownArguments(UnknownArgumentHandling.Error)`. [Syntax](syntax.md) gives all the rules.

### Converters of your own

A type that Commando cannot convert, or a value written in a way of its own, needs a converter: a class that
implements `IValueConverter`, from the `DustInTheWind.ConsoleTools.Commando.Conversion` namespace. It converts a single
value, the value of a parameter or one element of a collection, in the parsing culture:

```c#
internal class SizeConverter : IValueConverter
{
    public object Convert(string value, Type type, CultureInfo culture)
    {
        return value.EndsWith('k')
            ? long.Parse(value[..^1], culture) * 1024
            : long.Parse(value, culture);
    }
}
```

Give it to a parameter, which then uses it instead of the converter of its type. It needs a public constructor without
parameters:

```c#
[NamedParameter("size", Converter = typeof(SizeConverter))]
public long Size { get; set; }
```

Or register it on the builder for a type, and every parameter of that type uses it: see
[how to use the builder](how-to-use-builder-approach.md). An exception thrown by the converter makes the value invalid,
a usage error.

### In the help

`app help read` shows each option on a line: its name, its short name, `(?)` when it is optional, its type and its
description. An operand shows its `Order` instead of its names. The type is named in a word: `text`, `integer`,
`real`, `flag`, `character`, `date`, `time`, `date-time`, `date-time-with-offset`, `duration`, `encoding` or `guid`.
An enum is named by its values, like `Long|Short`, and a collection by its elements, like `list-of-texts`,
`list-of-date` or `list-of-(Long|Short)`. Any other type shows its .NET name.

`ValueName`, on both attributes, is shown instead of the type, as written, for the user to know what to type:

```c#
[NamedParameter("date", ShortName = 'd', ValueName = "yyyy-MM-dd", Description = "The day the sessions start on.")]
public DateOnly Date { get; set; }
```

```
 --date -d  yyyy-MM-dd The day the sessions start on.
```

For a collection, it names the whole value, like `ValueName = "yyyy-MM-dd,..."`.

`DefaultValueText`, on an optional parameter, says what the command does when the user does not give it. The help
shows it at the end of the description:

```c#
[NamedParameter("sessions", ShortName = 's', IsMandatory = false, DefaultValueText = "all sessions", Description = "The sessions to show.")]
public string[] Sessions { get; set; }
```

```
 --sessions -s (?) list-of-texts The sessions to show. (default: all sessions)
```

It is the text that the user reads, written by hand: Commando does not read the value of the property.

### Mistakes found when the application is built

The commands are checked when the application is built, before any command line is read. A mistake that would make a
parameter impossible to set, or a command line ambiguous, throws a `CommandDeclarationException`, which lists all of
them:

- two parameters of a command with the same name, or the same short name;
- two operands of a command with the same `Order`;
- an operand without an `Order`;
- a property with both a `NamedParameter` and an `AnonymousParameter`;
- a class that implements `IConsoleCommand<TViewModel>` for two view models;
- two classes with `HelpCommand`;
- a `Converter` that does not implement `IValueConverter`, or that cannot be created without arguments;
- a `DefaultValueText` on a mandatory parameter.

With the builder's `RunAsync`, the exception reaches the `HandleExceptions` handler, and the run exits with code 1.

## 4) Display the result

A command that implements `IConsoleCommand<TViewModel>` returns a view model, a plain class with the data to display:

```c#
internal class ReadFileViewModel
{
    public string FilePath { get; set; }

    public string Content { get; set; }
}
```

Every view of that view model displays it. A view implements `IView<TViewModel>`, or extends `ViewBase<TViewModel>`,
which adds helpers for writing to the console, like `WriteTitle`, `WriteValue`, `WriteInfo`, `WriteWarning` and
`WriteError`. They write to the console output of the application, the one chosen with `UseConsoleOutput`:
`WriteError` and `WriteWarning` to stderr, the others to stdout.

```c#
internal class ReadFileView : ViewBase<ReadFileViewModel>
{
    public override void Display(ReadFileViewModel viewModel)
    {
        WriteTitle("Reading a text file");
        WriteValue("File", viewModel.FilePath);
        WriteValueBelowName("Content", viewModel.Content);
    }
}
```

- The views are found in the same assemblies as the commands, and created by the container.
- A view displays only its exact view model type, not a derived one. It can implement `IView<TViewModel>` for several
  view models.
- A generic view class, like `TableView<TViewModel>`, is not a view itself: derive a class from it for each view
  model.
- For a command that implements `IConsoleCommand`, the command itself is the view model: an `IView<ReadFileCommand>`
  displays it.
- A command that returns `null` displays nothing.

## 5) The exit code

A command that succeeds ends the run with exit code 0. A command whose outcome is a failure the user expects, like a
search that finds nothing, chooses another code through its view model, which implements `IHasExitCode`:

```c#
internal class SearchViewModel : IHasExitCode
{
    public List<string> Matches { get; init; }

    public int ExitCode => Matches.Count > 0 ? 0 : 1;
}
```

The code is read once the views have displayed the view model. A command that implements `IConsoleCommand` is its
own view model, so it implements `IHasExitCode` itself. A command can still set `Environment.ExitCode`, which counts
when its view model does not implement `IHasExitCode`. Each run starts from 0, so a run never returns the code left
by a previous one, as in an application that runs several command lines.

An exception thrown by the command, or by a view, ends the run with exit code 1, and a usage error with exit code 2. The handlers set by
`HandleExceptions` and `HandleUsageErrors` can choose other codes. They receive the exception as it was thrown, so they
can react to its type.
