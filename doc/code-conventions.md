# Code conventions

Conventions for the C# code. `.editorconfig` holds the formatting settings, and checks some of these.

## Files and namespaces

- Indent with tabs. Files use LF line endings, and `.cs` files have no final newline.
- Put one type per file, named after it.
- Namespaces are file-scoped and match the folder.
- `using` directives go outside the namespace, `System` first.

## Types and members

- Use explicit types, never `var`.
- Prefer primary constructors.
- Use expression bodies for properties, accessors and lambdas, but not for methods or constructors.
- Public types and members carry an XML `<summary>`. Test methods are the exception: their name, a sentence in PascalCase (`CreatesANewInstanceAtEachCall`), says what they check.

## Lambda parameters

When a lambda passed to a LINQ method, or to a method like it such as `List<T>.RemoveAll`, has a single parameter that stands for the item being processed, name it `x`:

```csharp
return positions
	.Select(x => new PositionRow(x.Side, x.OpenTime, x.OpenPrice, x.CloseTime, x.ClosePrice, x.Profit))
	.ToList();

openPositions.RemoveAll(x => x.Position.IsClosed);
```

## Braces

Braces go on their own line. Prefer none around a body made of a single statement, in an `if`, `else`, `for`, `foreach`, `while` or `using`:

```csharp
if (lastBar is null)
	return;
```

A body whose single statement spans several lines keeps its braces, as `csharp_prefer_braces = when_multiline` in `.editorconfig` asks. That includes a statement holding a body of its own:

```csharp
foreach ((Position position, int closeBarIndex) in openPositions)
{
	if (closeBarIndex == barIndex)
		position.Close(bar.Time, bar.Open);
}
```

## Method order

When a method calls other methods of the same class, place them right after it, in the order it calls them, so that each one is found just below the code that uses it. Whether they are public or private, static or not, does not matter: the order of the calls comes first.

When a called method calls others in turn, they follow it the same way, before the next method of its caller: the class reads from top to bottom, depth first. A method called from several places follows the first of them.

```csharp
public void Run()        // calls Prepare, then Execute
private void Prepare()   // calls Load
private void Load()
private void Execute()
```
