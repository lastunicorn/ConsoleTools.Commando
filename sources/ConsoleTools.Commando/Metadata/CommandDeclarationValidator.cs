using System.Reflection;
using DustInTheWind.ConsoleTools.Commando.Conversion;

namespace DustInTheWind.ConsoleTools.Commando.Metadata;

/// <summary>
/// Finds the mistakes in the declaration of the commands: the ones that would otherwise show only when a user types
/// a command line, as a parameter that is never bound, or as a command line that matches two commands.
/// </summary>
internal static class CommandDeclarationValidator
{
	public static List<string> FindErrors(IReadOnlyCollection<CommandMetadata> commands)
	{
		List<string> errors = commands
			.SelectMany(FindErrors)
			.ToList();

		string helpCommandsError = FindHelpCommandsError(commands);

		if (helpCommandsError != null)
			errors.Add(helpCommandsError);

		return errors;
	}

	private static IEnumerable<string> FindErrors(CommandMetadata command)
	{
		return FindPropertiesWithSeveralAttributes(command)
			.Concat(FindParametersWithSameName(command))
			.Concat(FindParametersWithSameShortName(command))
			.Concat(FindOperandsWithSameOrder(command))
			.Concat(FindOperandsWithoutOrder(command))
			.Concat(FindInvalidConverters(command))
			.Concat(FindMandatoryParametersWithDefaultValue(command))
			.Concat(FindSeveralViewModels(command));
	}

	private static IEnumerable<string> FindPropertiesWithSeveralAttributes(CommandMetadata command)
	{
		return command.Type.GetProperties()
			.Where(x => x.GetCustomAttributes<CommandParameterAttribute>().Count() > 1)
			.Select(x => $"{command.Type.FullName}: the property {x.Name} has several parameter attributes. Give it a single [NamedParameter] or [AnonymousParameter].");
	}

	private static IEnumerable<string> FindParametersWithSameName(CommandMetadata command)
	{
		return command.EnumerateParameters()
			.Where(x => x.Name != null)
			.GroupBy(x => x.Name, StringComparer.Ordinal)
			.Where(x => x.Count() > 1)
			.Select(x => $"{command.Type.FullName}: the properties {JoinPropertyNames(x)} have the same name \"{x.Key}\".");
	}

	private static string JoinPropertyNames(IEnumerable<ParameterMetadata> parameters)
	{
		List<string> names = parameters
			.Select(x => x.PropertyInfo.Name)
			.ToList();

		return names.Count == 1
			? names[0]
			: string.Join(", ", names.Take(names.Count - 1)) + " and " + names[^1];
	}

	private static IEnumerable<string> FindParametersWithSameShortName(CommandMetadata command)
	{
		return command.EnumerateParameters()
			.Where(x => x.ShortName != 0)
			.GroupBy(x => x.ShortName)
			.Where(x => x.Count() > 1)
			.Select(x => $"{command.Type.FullName}: the properties {JoinPropertyNames(x)} have the same short name '{x.Key}'.");
	}

	private static IEnumerable<string> FindOperandsWithSameOrder(CommandMetadata command)
	{
		return command.EnumerateParameters()
			.Where(x => x.Order >= 1)
			.GroupBy(x => x.Order.Value)
			.Where(x => x.Count() > 1)
			.Select(x => $"{command.Type.FullName}: the operands {JoinPropertyNames(x)} have the same Order, {x.Key}.");
	}

	/// <summary>
	/// The <see cref="AnonymousParameterAttribute.Order"/> of an operand is 0 when it is not set, and an operand
	/// takes the argument at its position counted from 1, so it would never be bound.
	/// </summary>
	private static IEnumerable<string> FindOperandsWithoutOrder(CommandMetadata command)
	{
		return command.EnumerateParameters()
			.Where(x => x.Order < 1)
			.Select(x => x.Order == 0
				? $"{command.Type.FullName}: the operand {x.PropertyInfo.Name} has no Order. Set its Order to its position among the operands, starting at 1."
				: $"{command.Type.FullName}: the operand {x.PropertyInfo.Name} has the Order {x.Order}. Set its Order to its position among the operands, starting at 1.");
	}

	private static IEnumerable<string> FindInvalidConverters(CommandMetadata command)
	{
		return command.EnumerateParameters()
			.Where(x => x.ConverterType != null)
			.Select(x => FindConverterError(command, x))
			.Where(x => x != null);
	}

	/// <summary>
	/// The converter of a parameter is created with its constructor without parameters, when the first value of the
	/// parameter is converted.
	/// </summary>
	private static string FindConverterError(CommandMetadata command, ParameterMetadata parameter)
	{
		Type converterType = parameter.ConverterType;
		string converterName = $"{command.Type.FullName}: the converter {converterType.FullName} of the property {parameter.PropertyInfo.Name}";

		if (!typeof(IValueConverter).IsAssignableFrom(converterType))
			return $"{converterName} does not implement {nameof(IValueConverter)}.";

		if (converterType.IsAbstract || converterType.ContainsGenericParameters)
			return $"{converterName} cannot be created: it is abstract or generic.";

		if (!converterType.IsValueType && converterType.GetConstructor(Type.EmptyTypes) == null)
			return $"{converterName} has no public constructor without parameters.";

		return null;
	}

	/// <summary>
	/// The default value is the one of a parameter that the user does not give, and a mandatory parameter is always
	/// given.
	/// </summary>
	private static IEnumerable<string> FindMandatoryParametersWithDefaultValue(CommandMetadata command)
	{
		return command.EnumerateParameters()
			.Where(x => x.IsMandatory && x.DefaultValueText != null)
			.Select(x => $"{command.Type.FullName}: the property {x.PropertyInfo.Name} is mandatory and has a DefaultValueText. Remove it, or set IsMandatory = false.");
	}

	private static IEnumerable<string> FindSeveralViewModels(CommandMetadata command)
	{
		if (command.CommandKind != CommandKind.WithViewModel)
			return [];

		List<string> viewModelNames = command.Type.GetInterfaces()
			.Where(x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IConsoleCommand<>))
			.Select(x => x.GetGenericArguments()[0].Name)
			.ToList();

		if (viewModelNames.Count < 2)
			return [];

		string error = $"{command.Type.FullName}: the class implements IConsoleCommand<T> for several view models, {string.Join(", ", viewModelNames)}. A command returns a single view model.";
		return [error];
	}

	private static string FindHelpCommandsError(IEnumerable<CommandMetadata> commands)
	{
		List<string> helpCommandNames = commands
			.Where(x => x.IsHelpCommand)
			.Select(x => x.Type.FullName)
			.ToList();

		if (helpCommandNames.Count < 2)
			return null;

		return $"Several classes are declared as the help command: {string.Join(", ", helpCommandNames)}. Declare a single class with [HelpCommand].";
	}
}