using System.Reflection;
using DustInTheWind.ConsoleTools.Commando.Commands.Help;

namespace DustInTheWind.ConsoleTools.Commando.Metadata;

public class MetadataContext
{
	private bool isFrozen;

	public CommandMetadataCollection Commands { get; } = new();

	public ViewMetadataCollection Views { get; } = new();

	public void LoadFromCurrentAppDomain()
	{
		if (isFrozen)
			throw new ObjectFrozenException();

		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		LoadFrom(assemblies);
	}

	public void LoadFromAssemblyContaining<T>()
	{
		Assembly assembly = typeof(T).Assembly;
		LoadFrom(assembly);
	}

	/// <summary>
	/// Loads the commands and the views found in the specified assemblies. A type already loaded, as when an
	/// assembly is given twice, is skipped.
	/// </summary>
	public void LoadFrom(params Assembly[] assemblies)
	{
		if (isFrozen)
			throw new ObjectFrozenException();

		IEnumerable<Type> allTypes = assemblies
			.SelectMany(x => x.GetTypes());

		HashSet<Type> loadedTypes = Commands.GetCommandTypes()
			.Concat(Views.GetViewTypes())
			.ToHashSet();

		foreach (Type type in allTypes)
		{
			if (!loadedTypes.Add(type))
				continue;

			CommandMetadata commandMetadata = new(type);

			if (commandMetadata.CommandKind != CommandKind.None)
			{
				Commands.Add(commandMetadata);
				continue;
			}

			ViewMetadata viewMetadata = new(type);

			if (viewMetadata.IsViewType())
				Views.Add(viewMetadata);
		}
	}

	public void Clear()
	{
		if (isFrozen)
			throw new ObjectFrozenException();

		Commands.Clear();
		Views.Clear();
	}

	/// <summary>
	/// Forbids any more change to the commands and the views. Before that, a help command of the application
	/// replaces the built-in one, and the commands are checked for mistakes in their declaration. A second call does
	/// nothing.
	/// </summary>
	/// <exception cref="CommandDeclarationException">
	/// Commands are declared with mistakes, like two parameters with the same name, an operand without an
	/// <see cref="AnonymousParameterAttribute.Order"/>, or two help commands. The metadata is not frozen then.
	/// </exception>
	public void Freeze()
	{
		if (isFrozen)
			return;

		RemoveReplacedHelpCommand();
		ValidateCommands();

		isFrozen = true;

		Commands.Freeze();
		Views.Freeze();
	}

	/// <summary>
	/// The setup always loads the built-in help command. A class of the application marked with
	/// <see cref="HelpCommandAttribute"/> takes its place.
	/// </summary>
	private void RemoveReplacedHelpCommand()
	{
		bool hasOwnHelpCommand = Commands.Any(x => x.IsHelpCommand && x.Type != typeof(HelpCommand));

		if (!hasOwnHelpCommand)
			return;

		List<CommandMetadata> builtInHelpCommands = Commands
			.Where(x => x.Type == typeof(HelpCommand))
			.ToList();

		foreach (CommandMetadata builtInHelpCommand in builtInHelpCommands)
			Commands.Remove(builtInHelpCommand);
	}

	private void ValidateCommands()
	{
		List<string> errors = CommandDeclarationValidator.FindErrors(Commands);

		if (errors.Count > 0)
			throw new CommandDeclarationException(errors);
	}
}