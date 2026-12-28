# Command line syntax

The work is split in two:

- The syntax, an `ICliSyntax`, splits the arguments into tokens. It knows the prefixes and the separators, never the commands. It can be replaced: `PosixSyntax` is the default, `WindowsSyntax` is the other one.
- The core binds the tokens to the parameters of a command. It decides which word is the command name and which token is the value of an option, from the parameters, the same way for every syntax.

The syntax also writes the names of the parameters for the help and the usage errors (`--value` or `/value`), and compares the names typed by the user, of commands and of options, with the declared ones.

## Tokens

| Token                               | What it is                                                                                                                         |
| ----------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------- |
| Word (`WordToken`)                  | A bare argument. It may be the command name, an operand or the value of an option.                                                 |
| Literal (`LiteralToken`)            | An argument that the syntax forces to be an operand. It is never the command name, nor the value of an option.                     |
| Option (`OptionToken`)              | One option: its name, the declared name it is compared with (the name, the short name, or either), and an optional inline value.  |
| Short options (`ShortOptionsToken`) | Several short options written together, like `-abc`. The core expands them.                                                        |

Each token keeps the argument it comes from, as typed, and its index in the command line. The arguments are never trimmed: the shell has already removed the spaces that were not quoted.

## PosixSyntax (the default)

| Argument                       | Meaning                                                                                                      |
| ------------------------------ | ------------------------------------------------------------------------------------------------------------ |
| `--name`                       | An option, compared with the name of a parameter.                                                            |
| `--name=value`, `--name:value` | The same, with an inline value.                                                                              |
| `-n`                           | An option, compared with the short name of a parameter.                                                      |
| `-n=value`, `-n:value`         | The same, with an inline value.                                                                              |
| `-abc`                         | The short options `a`, `b` and `c`.                                                                          |
| `-abc=value`                   | The same, the inline value going to the last letter.                                                         |
| `-n5`                          | The short options `n` and `5`, unless `n` takes a value: then `n` takes `5` (see [Short options](#short-options)). |
| `--`                           | Ends the options: every argument after it is a literal.                                                      |
| `-`                            | A word. It usually stands for the standard input or output.                                                  |
| `/home/me`                     | A word: an argument starting with `/` is not an option.                                                      |

- The name ends at the first separator, so the value may contain the other one: `--value=12:30`, `--value=C:\data`, `--url=https://example.com`.
- The names are compared case-sensitively: `-v` and `-V` are different options.
- `PosixSyntaxOptions`:
  - `ValueSeparators`: the separators, `=` and `:` by default.
  - `IgnoreCase`: compares the names without regard to case, `false` by default.
  - `HelpOptionName`: the name of the [help option](#help-option), `help` by default. `null` turns it off.
  - `HelpOptionShortName`: its short name, `h` by default. `'\0'` turns it off.

## WindowsSyntax

| Argument                       | Meaning                                                                     |
| ------------------------------ | --------------------------------------------------------------------------- |
| `/name`                        | An option, compared with the name of a parameter, then with its short name. |
| `/name:value`, `/name=value`   | The same, with an inline value.                                             |
| `/`                            | A word.                                                                     |
| `--name`, `-n`, `-abc`, `--`   | Words, unless `AcceptPosixForms` is on.                                     |

- The name ends at the first separator: `/path:C:\data`.
- The names are compared without regard to case: `/HELP` is `/help`.
- Every argument starting with `/` is an option, so this syntax does not suit an application that takes Unix paths.
- `WindowsSyntaxOptions`:
  - `ValueSeparators`: the separators, `:` and `=` by default.
  - `IgnoreCase`: compares the names without regard to case, `true` by default.
  - `AcceptPosixForms`: accepts the `PosixSyntax` forms too (`--name`, `-n`, `-abc` and `--`), `false` by default.
  - `HelpOptionName`: the name of the [help option](#help-option), `?` by default. `null` turns it off.
  - `HelpOptionShortName`: its short name, none (`'\0'`) by default.

## Binding

The binding is the same for every syntax.

### Command name

- A first word that names a command is the command name. The other tokens are its arguments.
- A first word that names no command is the first operand of an anonymous command, when an anonymous command has a first operand (`Order = 1`). Otherwise it is an unknown command.
- When the command line starts with anything else, an option or a literal after `--`, the candidates are the anonymous commands.
- An empty command line runs the help command, and so does the [help option](#help-option). With no enabled help command, an empty command line is matched against the anonymous commands, as a command line that starts with an option: an anonymous command with no mandatory parameter runs. Otherwise it is a usage error.

### Options

- A flag (`bool` or `bool?`) takes only its inline value. It never takes the next token.
- Any other option takes its inline value, or else the next token, whatever it looks like. A literal is never a value: `--` ends the options, including one that waits for its value.
- An option that needs a value and has none is a usage error.

| Command line             | Result                                                |
| ------------------------ | ----------------------------------------------------- |
| `tool --force`           | `force` is `true`.                                    |
| `tool --force=false`     | `force` is `false`.                                   |
| `tool --force notes.txt` | `force` is `true`, and `notes.txt` is an operand.     |
| `tool --value 12`        | `value` is `12`.                                      |
| `tool --by -5`           | `by` is `-5`.                                         |
| `tool --value /home/me`  | `value` is `/home/me`.                                |
| `tool --value`           | A usage error: `Option '--value' needs a value.`      |
| `tool --value -- x`      | The same usage error.                                 |

- A collection option can be given several times: an array, a `List<T>`, a `HashSet<T>`, or one of their interfaces, like `IEnumerable<T>`, `IReadOnlyList<T>` or `ISet<T>`, of any element type. It gets the values of all of them, each one split at `,` and `;`: `-n a --name b,c` gives `a`, `b` and `c`. Each element is converted like a single value, and a set drops the repeated ones.
- Any other option given several times must have the same value each time, as in `-vvv`. Otherwise it is a usage error: `Option '--date' is given more than once.`

### Short options

- They are expanded letter by letter. A flag letter goes on to the next letter.
- A letter that takes a value, when it is not the last one, takes the rest of the argument as typed: `-n5` gives `n` = `5`, `-fn5` gives `f` = `true` and `n` = `5`, `-Dkey=value` gives `D` = `key=value`.
- The last letter takes the inline value, or else the next token: `-fn 5`.

### Operands

- The words and the literals left over are the operands, in their order.
- An anonymous parameter takes the operand at its 1-based `Order`. A used operand keeps its position.

### Unknown arguments

The unknown arguments are the arguments that no parameter of the command uses.

- An unknown option is one. When it has no inline value, it takes the word after it, which is an unknown argument too, rather than giving that word to an operand it was not meant for.
- An unknown letter in a group of short options is one, written alone, like `-x`. When it is the last letter and has no inline value, it takes the word after it too.
- The operands left over are unknown arguments.
- They are reported as typed, in their order, for the command that runs. Between several candidates, one that uses every argument that another one uses, and more, is chosen over it ([Matching a command](#matching-a-command)). What the application does with the ones left depends on its `UnknownArgumentHandling`, set on the builder with `HandleUnknownArguments`:
  - `Warn`, the default: a warning for each one, like `Unknown argument: --vlaue`, and the command runs.
  - `Error`: a usage error, and the command does not run: `Unknown arguments: --vlaue, 2. Did you mean --value?`
  - `Ignore`: nothing, and the command runs.
- The suggestion is the option of the command whose name is the closest to an unknown option: at most two edits away (a letter added, removed or replaced, or two letters swapped), ignoring case, and with less than half of the typed name changed. It is given for the first unknown option that has one. A short option, a single letter, has no suggestion.

### Help option

The help option asks for the help of a command: `--help` or `-h` with `PosixSyntax`, `/?` with `WindowsSyntax`. The syntax declares its names (`ICliSyntax.HelpOptionName` and `HelpOptionShortName`), and the core recognizes it with the same rules as any other option.

- It acts as a flag of every command that declares no parameter with its name or its short name. A command that declares one keeps it: with `--host -h`, `-h db1` is the host, and `--help` still asks for the help.
- It wins over every other mistake on the command line: unknown options, missing values, missing parameters are not reported.
- It takes no value: `--help=x` is an unknown option.
- It is recognized only when an enabled help command is loaded. Otherwise it is an unknown option.

| Command line               | Result                                                                   |
| -------------------------- | ------------------------------------------------------------------------ |
| `app price --help`         | The help of `price`, as `app help price`.                                |
| `app price -h`             | The same.                                                                |
| `app list -vh`             | The help of `list`, when `-v` is a flag: `h` is the next flag.           |
| `app price --help --value` | The help of `price`: the missing value is not reported.                  |
| `app price --value --help` | `--value` takes `--help` as its value.                                   |
| `app price -- --help`      | `--help` is an operand.                                                  |
| `app --help`               | The help of all the commands, as `app help`.                             |
| `app pirce --help`         | As `app help pirce`: `The command "pirce" does not exist.`, exit code 2. |
| `app help --help`          | The help of the `help` command.                                          |
| `app price /?`             | The help of `price`, with `WindowsSyntax`.                               |

An anonymous command has no name to ask the help for, so its help option shows the help of all the commands.

### Matching a command

Each candidate command binds the tokens with its own parameters. A candidate can run when each of its mandatory parameters gets a value and the tokens are bound with no error. It is a full match when each of its parameters gets a value, and a partial match when some optional ones get none. Of two candidates that can run:

- the one that uses every argument that the other one uses, and more, is the better match, whatever their parameters;
- between two that use the same arguments, a full match is better than a partial one;
- between two that use the same arguments and are both partial matches, the one of a command marked with `IsPreferred` is better than the one of a command that is not.

Then:

1. A candidate better than all the others runs. Several that can run, none of them better than all the others, are an error: two that use the same arguments and are both full matches, preferred or not, or both partial, with both commands preferred or neither of them, or two that each use an argument that the other one does not.
2. Otherwise, when a candidate asks for its help through the help option, the help command runs. With no candidate at all, the help option is looked for in the arguments alone.
3. Otherwise, the first candidate's binding error is reported (a missing value, a repeated option), or else its missing mandatory parameters.
4. No candidate is an unknown command.

So several commands can share a name, and the options choose the one that runs. With two `bars` commands, the first with a mandatory `--data` and an optional `--timeframe`, the second with the same options and a mandatory `--output`, and a `sessions` command without parameters beside one with a mandatory `--date` and an optional `--timezone`:

| Command line                                    | Result                                                                                   |
| ----------------------------------------------- | ---------------------------------------------------------------------------------------- |
| `app bars --data x`                             | The first `bars`: the second gets no `--output`.                                         |
| `app bars --data x --output y`                  | The second `bars`: the first does not use `--output y`.                                  |
| `app bars --data x --timeframe 5m --output y`   | The second `bars`, though the first gets a value for each of its parameters.             |
| `app bars --data x --output y --vlaue 2`        | The second `bars`, with `--vlaue 2` unknown: the first does not use `--output y` either. |
| `app sessions`                                  | The `sessions` without parameters.                                                       |
| `app sessions --date 2025-03-10`                | The `sessions` with `--date`: the other one uses no argument.                            |
| `app sessions --date 2025-03-10 --timezone UTC` | The same, though the other one is a full match too.                                      |

Commands whose options are all optional are both partial matches of a command line that gives none of them, so `IsPreferred` chooses between them. With a `sessions` command that has an optional `--sessions`, marked with `IsPreferred = true`, beside one that has an optional `--sessions` and an optional `--date`:

| Command line                     | Result                                                                           |
| -------------------------------- | -------------------------------------------------------------------------------- |
| `app sessions`                   | The first: both use every argument and both are partial, the first is preferred. |
| `app sessions --sessions London` | The first, which gets a value for each of its parameters.                        |
| `app sessions --date 2025-03-10` | The second: the first does not use `--date 2025-03-10`.                          |

Without `IsPreferred`, or with it on both commands, `app sessions` is an error.

`[CommandOrder]` does not break a tie, and `IsPreferred` breaks only a tie between partial matches. `app help bars` describes both `bars` commands, each with its usage and its options, and `app help` lists the name once, with the description of each command.

### Values

- The value of a flag given without one is `true`.
- Any other value is converted to the type of the parameter, in the invariant culture, so that a command line means the same on every machine: `--price 1.5`, `--date 2026-01-15`. The application can choose another culture, with `UseParsingCulture` on the builder.
- A `DateTime` given with an offset, like `2026-01-05T10:28:00Z` or `+02:00`, is converted to UTC, with the `Utc` kind. One without an offset is kept as typed, with the `Unspecified` kind. A `DateTimeOffset` given without an offset is taken as UTC.
- An enum takes the name of one of its values, case ignored, as the help lists them: `--group-by date` for `Session|Date`. A number, or names separated by commas, is an invalid value, even when it would be a value of the enum. A `[Flags]` enum takes several names separated by `|`, and combines them: `--access "read|write"`, quoted, since the shell takes a bare `|` for a pipe. An enum with a `TypeConverter` of its own, given by `[TypeConverter(...)]`, is converted by it instead.
- An empty value, as in `--count=`, is `null` for a nullable type, like `int?`.
- The application can convert a type in its own way, with an `IValueConverter`: for a type, with `AddValueConverter` on the builder, or for a parameter, with `Converter = typeof(...)` on its attribute.
