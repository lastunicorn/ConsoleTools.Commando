using System.Reflection;
using System.Runtime.ExceptionServices;
using DustInTheWind.ConsoleTools.Commando.Analysis;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Syntax;

namespace DustInTheWind.ConsoleTools.Commando.Routing;

public class CommandRouter
{
	private readonly MetadataContext metadataContext;
	private readonly ICommandFactory commandFactory;
	private readonly ICliSyntax cliSyntax;

	/// <summary>
	/// Initializes a new instance of the <see cref="CommandRouter"/> class.
	/// </summary>
	/// <param name="metadataContext">The commands and views.</param>
	/// <param name="commandFactory">Creates the commands and the views.</param>
	/// <param name="cliSyntax">Compares the names typed on the command line, and writes the parameter names in the usage errors.</param>
	public CommandRouter(MetadataContext metadataContext, ICommandFactory commandFactory, ICliSyntax cliSyntax)
	{
		this.metadataContext = metadataContext ?? throw new ArgumentNullException(nameof(metadataContext));
		this.commandFactory = commandFactory ?? throw new ArgumentNullException(nameof(commandFactory));
		this.cliSyntax = cliSyntax ?? throw new ArgumentNullException(nameof(cliSyntax));
	}

	public event EventHandler<CommandCreatedEventArgs> CommandCreated;

	/// <summary>
	/// Finds the command that matches the command line, sets its parameters, executes it and displays its views.
	/// </summary>
	public async Task Execute(TokenizedCommandLine commandLine)
	{
		RequestAnalysis requestAnalysis = AnalyzeRequest(commandLine);

		switch (requestAnalysis.MatchedCommand.CommandKind)
		{
			case CommandKind.None:
				throw new TypeIsNotCommandException(requestAnalysis.MatchedCommand.Type);

			case CommandKind.WithoutResult:
				await ExecuteCommandWithoutResult(commandLine, requestAnalysis);
				break;

			case CommandKind.WithResult:
				await ExecuteCommandWithResult(commandLine, requestAnalysis);
				break;

			default:
				throw new ArgumentOutOfRangeException();
		}
	}

	private RequestAnalysis AnalyzeRequest(TokenizedCommandLine commandLine)
	{
		RequestAnalysis requestAnalysis = new(commandLine, metadataContext, cliSyntax);

		switch (requestAnalysis.MatchType)
		{
			case RequestMatchType.NoMatch:
				throw new UnknownCommandException(requestAnalysis.CommandName);

			case RequestMatchType.Partial:
			case RequestMatchType.Full:
			case RequestMatchType.Help:
				return requestAnalysis;

			case RequestMatchType.OnlyName:
				throw new ParameterMissingException(requestAnalysis.CommandName, requestAnalysis.MissingParameterNames);

			case RequestMatchType.InvalidArguments:
				throw requestAnalysis.Error;

			case RequestMatchType.Multiple:
				throw new MultipleCommandsMatchException(requestAnalysis.CommandName);

			default:
				throw new Exception("Invalid RequestMatchType. The analysis of the command failed in an unexpected way.");
		}
	}

	private async Task ExecuteCommandWithoutResult(TokenizedCommandLine commandLine, RequestAnalysis requestAnalysis)
	{
		CommandMetadata commandMetadata = requestAnalysis.MatchedCommand;
		IConsoleCommand consoleCommand = commandFactory.Create(commandMetadata) as IConsoleCommand;

		if (consoleCommand == null)
			throw new InvalidOperationException($"The command factory did not create the command {commandMetadata.Type.FullName}.");

		requestAnalysis.SetParameters(consoleCommand);
		RaiseCommandCreatedEvent(commandLine, requestAnalysis.UnusedArguments, consoleCommand);
		await consoleCommand.Execute();
		ExecuteViewsFor(consoleCommand);
	}

	private async Task ExecuteCommandWithResult(TokenizedCommandLine commandLine, RequestAnalysis requestAnalysis)
	{
		try
		{
			CommandMetadata commandMetadata = requestAnalysis.MatchedCommand;
			object consoleCommand = commandFactory.Create(commandMetadata);

			if (consoleCommand == null)
				throw new InvalidOperationException($"The command factory did not create the command {commandMetadata.Type.FullName}.");

			requestAnalysis.SetParameters(consoleCommand);
			RaiseCommandCreatedEvent(commandLine, requestAnalysis.UnusedArguments, consoleCommand);

			Type commandType = consoleCommand.GetType();
			MethodInfo executeMemberInfo = commandType.GetMethod(nameof(IConsoleCommand<object>.Execute));

			object viewModel = await executeMemberInfo.InvokeAsync(consoleCommand);
			ExecuteViewsFor(viewModel);
		}
		catch (TargetInvocationException ex)
		{
			if (ex.InnerException is CommandUsageException)
				ExceptionDispatchInfo.Throw(ex.InnerException);

			if (ex.InnerException != null)
				throw new Exception("Command execution error. " + ex.InnerException.Message, ex);

			throw;
		}
	}

	private void RaiseCommandCreatedEvent(TokenizedCommandLine commandLine, IReadOnlyList<string> unusedArguments, object consoleCommand)
	{
		CommandCreatedEventArgs args = new()
		{
			Args = commandLine.Args.ToArray(),
			CommandFullName = consoleCommand.GetType().FullName,
			UnusedArguments = unusedArguments
		};

		OnCommandCreated(args);
	}

	private void ExecuteViewsFor(object viewModel)
	{
		Type commandResultType = viewModel.GetType();

		IEnumerable<Type> viewTypes = metadataContext.Views.GetViewTypesForModel(commandResultType);
		MethodInfo displayMethodInfo = typeof(IView<>).MakeGenericType(commandResultType)
			.GetMethod(nameof(IView<object>.Display));

		foreach (Type viewType in viewTypes)
		{
			object view = commandFactory.CreateView(viewType);
			displayMethodInfo.Invoke(view, [viewModel]);
		}
	}

	protected virtual void OnCommandCreated(CommandCreatedEventArgs e)
	{
		CommandCreated?.Invoke(this, e);
	}
}