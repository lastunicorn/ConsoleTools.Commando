using System.Reflection;

namespace DustInTheWind.ConsoleTools.Commando.Metadata;

/// <summary>
/// Provides metadata about a command, like its name, description, etc.
/// </summary>
public class CommandMetadata
{
	private CommandAttribute commandAttribute;
	private CommandOrderAttribute commandOrderAttribute;
	private readonly List<string> descriptionLines;
	private readonly IReadOnlyList<ParameterMetadata> parameters = [];

	public string Name { get; }

	public IReadOnlyList<string> DescriptionLines => descriptionLines;

	public Type Type { get; }

	public CommandKind CommandKind { get; }

	public int Order => commandOrderAttribute?.Order ?? int.MaxValue;

	public bool IsEnabled => commandAttribute?.Enabled ?? true;

	/// <summary>
	/// Gets a value that specifies if the command is marked with <see cref="CommandAttribute.IsPreferred"/>: of
	/// several commands that use every argument, and that each leave some optional parameters without a value, it is
	/// the one that runs.
	/// </summary>
	public bool IsPreferred => commandAttribute?.IsPreferred ?? false;

	public bool IsHelpCommand { get; private set; }

	public CommandMetadata(Type commandType)
	{
		Type = commandType ?? throw new ArgumentNullException(nameof(commandType));

		CommandKind = ComputeCommandKind(commandType);

		if (CommandKind != CommandKind.None)
		{
			RetrieveAttributes();
			Name = ComputeCommandName();
			descriptionLines = ComputeDescription();
			parameters = ComputeParameters();
		}
	}

	/// <summary>
	/// A command is a class that can be created: not abstract, and not a generic class definition, like
	/// <c>CommandBase&lt;T&gt;</c>.
	/// </summary>
	private static CommandKind ComputeCommandKind(Type type)
	{
		if (!type.IsClass || type.IsAbstract || type.ContainsGenericParameters)
			return CommandKind.None;

		bool isNonGenericCommand = typeof(IConsoleCommand).IsAssignableFrom(type);

		if (isNonGenericCommand)
			return CommandKind.WithoutViewModel;

		bool isGenericCommand = type.GetInterfaces()
			.Any(x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IConsoleCommand<>));

		if (isGenericCommand)
			return CommandKind.WithViewModel;

		return CommandKind.None;
	}

	private void RetrieveAttributes()
	{
		commandAttribute = Type.GetCustomAttributes(typeof(CommandAttribute), false)
			.Cast<CommandAttribute>()
			.SingleOrDefault();

		IsHelpCommand = commandAttribute is HelpCommandAttribute;

		commandOrderAttribute = Type.GetCustomAttributes(typeof(CommandOrderAttribute), false)
			.Cast<CommandOrderAttribute>()
			.FirstOrDefault();
	}

	private string ComputeCommandName()
	{
		if (commandAttribute is NamedCommandAttribute namedCommandAttribute)
			return namedCommandAttribute.Name;

		return null;
	}

	private List<string> ComputeDescription()
	{
		List<string> lines = new();

		if (commandAttribute != null && !string.IsNullOrEmpty(commandAttribute.Description))
			lines.Add(commandAttribute.Description);

		return lines;
	}

	/// <summary>
	/// A property with several parameter attributes takes the first one. <see cref="MetadataContext.Freeze"/>
	/// reports it as a mistake.
	/// </summary>
	private IReadOnlyList<ParameterMetadata> ComputeParameters()
	{
		return Type.GetProperties()
			.Select(x =>
			{
				CommandParameterAttribute customAttribute = x.GetCustomAttributes<CommandParameterAttribute>()
					.FirstOrDefault();

				return customAttribute == null
					? null
					: new ParameterMetadata(x, customAttribute);
			})
			.Where(x => x != null)
			.ToList()
			.AsReadOnly();
	}

	/// <summary>
	/// Returns the parameters of the command, the properties that have a parameter attribute. They are computed
	/// once: each call returns the same objects.
	/// </summary>
	public IEnumerable<ParameterMetadata> EnumerateParameters()
	{
		return parameters;
	}

	public IEnumerable<ParameterMetadata> EnumerateNamedParameters()
	{
		return EnumerateParameters()
			.Where(x => x.Name != null || x.ShortName != 0);
	}

	public override string ToString()
	{
		return Name ?? "anonymous command " + Order;
	}
}