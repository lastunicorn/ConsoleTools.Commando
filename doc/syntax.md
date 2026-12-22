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

## Binding

The binding is the same for every syntax.

### Command name

- A first word that names a command is the command name. The other tokens are its arguments.
- A first word that names no command is the first operand of an anonymous command, when an anonymous command has a first operand (`Order = 1`). Otherwise it is an unknown command.
- When the command line starts with anything else, an option or a literal after `--`, the candidates are the anonymous commands.
- An empty command line runs the help command.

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

- A list option (`List<string>`, `List<int>`) can be given several times. It gets the values of all of them, each one split at `,` and `;`: `-n a --name b,c` gives `a`, `b` and `c`.
- Any other option given several times must have the same value each time, as in `-vvv`. Otherwise it is a usage error: `Option '--date' is given more than once.`

### Short options

- They are expanded letter by letter. A flag letter goes on to the next letter.
- A letter that takes a value, when it is not the last one, takes the rest of the argument as typed: `-n5` gives `n` = `5`, `-fn5` gives `f` = `true` and `n` = `5`, `-Dkey=value` gives `D` = `key=value`.
- The last letter takes the inline value, or else the next token: `-fn 5`.

### Operands

- The words and the literals left over are the operands, in their order.
- An anonymous parameter takes the operand at its 1-based `Order`. A used operand keeps its position.

### Unused arguments

- An unknown option is unused. When it has no inline value, it takes the word after it, which is unused too, rather than giving that word to an operand it was not meant for.
- An unknown letter in a group of short options is unused, written alone, like `-x`. When it is the last letter and has no inline value, it takes the word after it too.
- The operands left over are unused.
- The unused arguments are reported as typed, in their order: `Unknown argument: --vlaue`.

### Matching a command

Each candidate command binds the tokens with its own parameters. Then:

1. Exactly one full match wins, and several are an error.
2. Otherwise, exactly one partial match (only optional parameters unmatched) wins, and several are an error.
3. Otherwise, the first candidate's binding error is reported (a missing value, a repeated option), or else its missing mandatory parameters.
4. No candidate is an unknown command.

### Values

- The value of a flag given without one is `true`.
- Any other value is converted to the type of the parameter, in the current culture.
