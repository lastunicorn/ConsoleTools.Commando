using System.Collections.Concurrent;
using System.Reflection;
using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;

namespace DustInTheWind.ConsoleTools.Commando.Execution;

/// <summary>
/// Runs the command of a <see cref="CommandBinding"/>: it creates the command, converts and sets the values of its
/// parameters, executes it and displays its views. The commands and the views are called through their interfaces, so
/// their exceptions arrive as they were thrown, with their own type and stack trace.
/// </summary>
/// <param name="metadataContext">The views of the view models.</param>
/// <param name="commandFactory">Creates the commands and the views.</param>
/// <param name="valueConverter">Converts the values of the parameters to their types.</param>
/// <param name="cliSyntax">Writes the parameter names in the usage errors.</param>
/// <param name="consoleOutput">
/// The output of the views: a view that derives from <see cref="EnhancedConsole"/>, like a
/// <see cref="ViewBase{TViewModel}"/>, receives it in its <see cref="EnhancedConsole.ConsoleOutput"/> before it
/// displays its view model.
/// </param>
public class CommandExecutor(MetadataContext metadataContext, ICommandFactory commandFactory, ValueConverter valueConverter, ICliSyntax cliSyntax, IConsoleOutput consoleOutput)
{
	/// <summary>
	/// Calls <see cref="IConsoleCommand{TViewModel}.Execute"/> of a command, by the type of the command, since its
	/// view model type is known only at run time.
	/// </summary>
	private static readonly ConcurrentDictionary<Type, Func<object, Task<object>>> ExecuteDelegates = new();

	/// <summary>
	/// Calls <see cref="IView{TViewModel}.Display"/> of a view, by the type of the view model.
	/// </summary>
	private static readonly ConcurrentDictionary<Type, Action<object, object>> DisplayDelegates = new();

	private readonly MetadataContext metadataContext = metadataContext ?? throw new ArgumentNullException(nameof(metadataContext));
	private readonly ICommandFactory commandFactory = commandFactory ?? throw new ArgumentNullException(nameof(commandFactory));
	private readonly ValueConverter valueConverter = valueConverter ?? throw new ArgumentNullException(nameof(valueConverter));
	private readonly ICliSyntax cliSyntax = cliSyntax ?? throw new ArgumentNullException(nameof(cliSyntax));
	private readonly IConsoleOutput consoleOutput = consoleOutput ?? throw new ArgumentNullException(nameof(consoleOutput));

	/// <summary>
	/// Creates the command, sets its parameters, executes it, and displays its view model with every view of that
	/// exact type. The view model of an <see cref="IConsoleCommand"/> is the command itself. A <c>null</c> view model
	/// is not displayed.
	/// </summary>
	/// <returns>The view model, once displayed, or <c>null</c>.</returns>
	/// <exception cref="InvalidParameterValueException">A value cannot be converted to the type of its parameter.</exception>
	public async Task<object> ExecuteAsync(CommandBinding commandBinding)
	{
		if (commandBinding == null)
			throw new ArgumentNullException(nameof(commandBinding));

		CommandMetadata commandMetadata = commandBinding.Command;
		object command = CreateCommand(commandMetadata);

		SetParameters(commandBinding, command);

		object viewModel = await ExecuteCommand(commandMetadata, command);
		DisplayViews(viewModel);

		return viewModel;
	}

	private object CreateCommand(CommandMetadata commandMetadata)
	{
		if (commandMetadata.CommandKind == CommandKind.None)
			throw new TypeIsNotCommandException(commandMetadata.Type);

		object command = commandFactory.CreateCommand(commandMetadata);

		if (!commandMetadata.Type.IsInstanceOfType(command))
			throw new InvalidOperationException($"The command factory did not create the command {commandMetadata.Type.FullName}.");

		return command;
	}

	/// <summary>
	/// The properties are set without wrapping the exceptions of their setters, as the reflection does by default.
	/// </summary>
	private void SetParameters(CommandBinding commandBinding, object command)
	{
		foreach ((ParameterMetadata parameter, IReadOnlyList<string> values) in commandBinding.Values)
		{
			object value = ConvertValues(commandBinding, parameter, values);
			parameter.PropertyInfo.SetValue(command, value, BindingFlags.DoNotWrapExceptions, null, null, null);
		}
	}

	private object ConvertValues(CommandBinding commandBinding, ParameterMetadata parameter, IReadOnlyList<string> values)
	{
		try
		{
			return valueConverter.Convert(parameter, values);
		}
		catch (InvalidParameterValueException ex) when (ex.CommandName == null)
		{
			string parameterName = cliSyntax.FormatParameterName(parameter);
			throw new InvalidParameterValueException(commandBinding.CommandName, parameterName, ex.Value, ex.InnerException);
		}
	}

	private static async Task<object> ExecuteCommand(CommandMetadata commandMetadata, object command)
	{
		switch (commandMetadata.CommandKind)
		{
			case CommandKind.WithoutViewModel:
				IConsoleCommand consoleCommand = (IConsoleCommand)command;
				await consoleCommand.Execute();
				return command;

			case CommandKind.WithViewModel:
				Func<object, Task<object>> execute = ExecuteDelegates.GetOrAdd(commandMetadata.Type, CreateExecuteDelegate);
				return await execute(command);

			default:
				throw new ArgumentOutOfRangeException(nameof(commandMetadata), commandMetadata.CommandKind, "The type is not a command.");
		}
	}

	private static Func<object, Task<object>> CreateExecuteDelegate(Type commandType)
	{
		Type viewModelType = commandType.GetInterfaces()
			.First(x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IConsoleCommand<>))
			.GetGenericArguments()[0];

		return typeof(CommandExecutor)
			.GetMethod(nameof(ExecuteCommandWithViewModel), BindingFlags.NonPublic | BindingFlags.Static)
			.MakeGenericMethod(viewModelType)
			.CreateDelegate<Func<object, Task<object>>>();
	}

	private static async Task<object> ExecuteCommandWithViewModel<TViewModel>(object command)
	{
		IConsoleCommand<TViewModel> consoleCommand = (IConsoleCommand<TViewModel>)command;
		return await consoleCommand.Execute();
	}

	private void DisplayViews(object viewModel)
	{
		if (viewModel == null)
			return;

		Type viewModelType = viewModel.GetType();

		List<Type> viewTypes = metadataContext.Views.GetViewTypesForModel(viewModelType)
			.ToList();

		if (viewTypes.Count == 0)
			return;

		Action<object, object> display = DisplayDelegates.GetOrAdd(viewModelType, CreateDisplayDelegate);

		foreach (Type viewType in viewTypes)
		{
			object view = commandFactory.CreateView(viewType);

			if (!viewType.IsInstanceOfType(view))
				throw new InvalidOperationException($"The command factory did not create the view {viewType.FullName}.");

			if (view is EnhancedConsole enhancedConsole)
				enhancedConsole.ConsoleOutput = consoleOutput;

			display(view, viewModel);
		}
	}

	private static Action<object, object> CreateDisplayDelegate(Type viewModelType)
	{
		return typeof(CommandExecutor)
			.GetMethod(nameof(DisplayView), BindingFlags.NonPublic | BindingFlags.Static)
			.MakeGenericMethod(viewModelType)
			.CreateDelegate<Action<object, object>>();
	}

	private static void DisplayView<TViewModel>(object view, object viewModel)
	{
		IView<TViewModel> typedView = (IView<TViewModel>)view;
		typedView.Display((TViewModel)viewModel);
	}
}