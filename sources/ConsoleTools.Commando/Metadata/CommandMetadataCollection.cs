using System.Collections.ObjectModel;

namespace DustInTheWind.ConsoleTools.Commando.Metadata;

public class CommandMetadataCollection : Collection<CommandMetadata>
{
	public bool IsFrozen { get; private set; }

	protected override void InsertItem(int index, CommandMetadata item)
	{
		if (IsFrozen)
			throw new ObjectFrozenException();

		base.InsertItem(index, item);
	}

	protected override void SetItem(int index, CommandMetadata item)
	{
		if (IsFrozen)
			throw new ObjectFrozenException();

		base.SetItem(index, item);
	}

	protected override void RemoveItem(int index)
	{
		if (IsFrozen)
			throw new ObjectFrozenException();

		base.RemoveItem(index);
	}

	protected override void ClearItems()
	{
		if (IsFrozen)
			throw new ObjectFrozenException();

		base.ClearItems();
	}

	public IEnumerable<Type> GetCommandTypes()
	{
		return Items.Select(x => x.Type);
	}

	/// <summary>
	/// Returns the first enabled command with the specified name, in the order of the commands.
	/// </summary>
	/// <param name="commandName">The name of the command.</param>
	/// <param name="nameComparer">Compares the names. The default one is case-sensitive.</param>
	public CommandMetadata GetByName(string commandName, StringComparer nameComparer = null)
	{
		StringComparer comparer = nameComparer ?? StringComparer.Ordinal;

		return Items
			.Where(x => x.IsEnabled && comparer.Equals(x.Name, commandName))
			.MinBy(x => x.Order);
	}

	/// <summary>
	/// Returns the enabled commands with the specified name, in the order of the commands.
	/// </summary>
	/// <param name="commandName">The name of the commands.</param>
	/// <param name="nameComparer">Compares the names. The default one is case-sensitive.</param>
	public IEnumerable<CommandMetadata> GetAllByName(string commandName, StringComparer nameComparer = null)
	{
		StringComparer comparer = nameComparer ?? StringComparer.Ordinal;

		return Items
			.Where(x => x.IsEnabled && comparer.Equals(x.Name, commandName))
			.OrderBy(x => x.Order);
	}

	public IEnumerable<CommandMetadata> GetNamed()
	{
		return Items
			.Where(x => x.IsEnabled && !x.IsHelpCommand && x.Name != null)
			.OrderBy(x => x.Order)
			.ThenBy(x => x.Name)
			.Concat(new[] { GetHelpCommand() });
	}

	public IEnumerable<CommandMetadata> GetAllAnonymous()
	{
		return Items
			.Where(x => x.IsEnabled && x.Name == null)
			.OrderBy(x => x.Order)
			.ThenBy(x => x.Name);
	}

	public CommandMetadata GetHelpCommand()
	{
		return Items.FirstOrDefault(x => x.IsHelpCommand);
	}

	public void Freeze()
	{
		IsFrozen = true;
	}
}