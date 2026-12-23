using System.Reflection;
using DustInTheWind.ConsoleTools.Commando.Execution;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;

namespace DustInTheWind.ConsoleTools.Commando;

/// <summary>
/// A command line application: it resolves the command that a command line runs, executes it and displays its views.
/// </summary>
public class Application
{
	private readonly ICliSyntax cliSyntax;
	private readonly CommandResolver commandResolver;
	private readonly CommandExecutor commandExecutor;
	private readonly MetadataContext metadataContext;
	private readonly IConsoleOutput consoleOutput;
	private UnknownArgumentHandling unknownArgumentHandling = UnknownArgumentHandling.Warn;

	/// <summary>
	/// The name of the application, as typed on the command line. It defaults to the name of the entry assembly.
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// What the application does with the arguments that no parameter of the command uses, like a misspelled option:
	/// write a warning for each one and run the command (<see cref="Commando.UnknownArgumentHandling.Warn"/>, the
	/// default), report a usage error without running the command (<see cref="Commando.UnknownArgumentHandling.Error"/>),
	/// or ignore them (<see cref="Commando.UnknownArgumentHandling.Ignore"/>).
	/// </summary>
	/// <exception cref="ArgumentOutOfRangeException">The value is not one of the values of <see cref="Commando.UnknownArgumentHandling"/>.</exception>
	public UnknownArgumentHandling UnknownArgumentHandling
	{
		get => unknownArgumentHandling;
		set => unknownArgumentHandling = Enum.IsDefined(value)
			? value
			: throw new ArgumentOutOfRangeException(nameof(value), value, "Unknown way of handling the unknown arguments.");
	}

	/// <summary>
	/// Raised when a run starts.
	/// </summary>
	public event EventHandler Starting;

	/// <summary>
	/// Raised when a run ends, whether it succeeded or failed.
	/// </summary>
	public event EventHandler Ended;

	/// <summary>
	/// Raised when a run fails because of a mistake on the command line, like an unknown command, a missing
	/// parameter or an invalid value. Without a handler that sets <see cref="UsageErrorEventArgs.IsHandled"/>,
	/// the application writes the error to the standard error, followed by a hint to the help command.
	/// </summary>
	public event EventHandler<UsageErrorEventArgs> UsageError;

	/// <summary>
	/// Raised when a run fails because of any other exception, like one thrown by a command. Usage errors are
	/// raised through <see cref="UsageError"/> instead. Without a handler that sets
	/// <see cref="UnhandledApplicationExceptionEventArgs.IsHandled"/>, the application writes the error to the
	/// standard error.
	/// </summary>
	public event EventHandler<UnhandledApplicationExceptionEventArgs> UnhandledApplicationException;

	/// <summary>
	/// Initializes a new instance of the <see cref="Application"/> class.
	/// </summary>
	/// <param name="cliSyntax">Splits the command line into tokens, and compares the command names.</param>
	/// <param name="commandResolver">Finds the command selected by the command line.</param>
	/// <param name="commandExecutor">Runs the command and displays its views.</param>
	/// <param name="metadataContext">The commands and views, used to point usage errors to the help command.</param>
	/// <param name="consoleOutput">Receives the errors and the warnings of the application, on its standard error.</param>
	public Application(ICliSyntax cliSyntax, CommandResolver commandResolver, CommandExecutor commandExecutor, MetadataContext metadataContext, IConsoleOutput consoleOutput)
	{
		this.cliSyntax = cliSyntax ?? throw new ArgumentNullException(nameof(cliSyntax));
		this.commandResolver = commandResolver ?? throw new ArgumentNullException(nameof(commandResolver));
		this.commandExecutor = commandExecutor ?? throw new ArgumentNullException(nameof(commandExecutor));
		this.metadataContext = metadataContext ?? throw new ArgumentNullException(nameof(metadataContext));
		this.consoleOutput = consoleOutput ?? throw new ArgumentNullException(nameof(consoleOutput));

		Assembly assembly = Assembly.GetEntryAssembly();
		AssemblyName assemblyName = assembly?.GetName();
		Name = assemblyName?.Name ?? string.Empty;
	}

	/// <summary>
	/// Runs the command selected by the command line, then displays its views. The run starts by setting
	/// <see cref="Environment.ExitCode"/> to 0, so that it never returns the exit code left by a previous run.
	/// </summary>
	/// <param name="args">The arguments of the command line.</param>
	/// <returns>
	/// The exit code of the run, also written to <see cref="Environment.ExitCode"/>.
	/// A successful run returns the <see cref="IHasExitCode.ExitCode"/> of the view model, when it implements
	/// <see cref="IHasExitCode"/>, or else the current <see cref="Environment.ExitCode"/>, 0 unless the command set it.
	/// A usage error returns <see cref="UsageErrorEventArgs.ExitCode"/>, 2 unless the <see cref="UsageError"/>
	/// handler changed it. Any other failure returns <see cref="UnhandledApplicationExceptionEventArgs.ExitCode"/>,
	/// 1 unless the <see cref="UnhandledApplicationException"/> handler changed it.
	/// </returns>
	public async Task<int> RunAsync(string[] args)
	{
		Environment.ExitCode = 0;

		try
		{
			OnStarting();

			TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);
			CommandBinding commandBinding = commandResolver.Resolve(commandLine);

			HandleUnknownArguments(commandBinding);
			object viewModel = await commandExecutor.ExecuteAsync(commandBinding);

			int exitCode = viewModel is IHasExitCode hasExitCode
				? hasExitCode.ExitCode
				: Environment.ExitCode;

			Environment.ExitCode = exitCode;
			return exitCode;
		}
		catch (CommandUsageException ex)
		{
			UsageErrorEventArgs eventArgs = new(ex);
			OnUsageError(eventArgs);

			if (!eventArgs.IsHandled)
				WriteUsageError(ex);

			Environment.ExitCode = eventArgs.ExitCode;
			return eventArgs.ExitCode;
		}
		catch (Exception ex)
		{
			UnhandledApplicationExceptionEventArgs eventArgs = new(ex);
			OnUnhandledException(eventArgs);

			if (!eventArgs.IsHandled)
				WriteUnhandledException(consoleOutput, ex);

			Environment.ExitCode = eventArgs.ExitCode;
			return eventArgs.ExitCode;
		}
		finally
		{
			OnEnded();
		}
	}

	protected virtual void OnStarting()
	{
		Starting?.Invoke(this, EventArgs.Empty);
	}

	/// <summary>
	/// The arguments that no parameter of the command uses are handled before the command is created, as
	/// <see cref="UnknownArgumentHandling"/> says.
	/// </summary>
	/// <exception cref="UnknownArgumentException">There are such arguments, and they are handled as an error.</exception>
	private void HandleUnknownArguments(CommandBinding commandBinding)
	{
		if (commandBinding.UnknownArguments.Count == 0)
			return;

		switch (UnknownArgumentHandling)
		{
			case UnknownArgumentHandling.Warn:
				WriteUnknownArguments(commandBinding);
				break;

			case UnknownArgumentHandling.Error:
				throw new UnknownArgumentException(commandBinding.CommandName, commandBinding.UnknownArguments, commandBinding.Suggestion);

			case UnknownArgumentHandling.Ignore:
				break;

			default:
				throw new ArgumentOutOfRangeException();
		}
	}

	private void WriteUnknownArguments(CommandBinding commandBinding)
	{
		foreach (string unknownArgument in commandBinding.UnknownArguments)
			consoleOutput.Error.WriteLine($"Unknown argument: {unknownArgument}", ConsoleColor.DarkYellow);
	}

	protected virtual void OnUsageError(UsageErrorEventArgs e)
	{
		UsageError?.Invoke(this, e);
	}

	private void WriteUsageError(CommandUsageException ex)
	{
		consoleOutput.Error.WriteLine(ex.Message, CustomConsole.ErrorColor);

		string helpHint = BuildHelpHint(ex.CommandName);

		if (helpHint != null)
			consoleOutput.Error.WriteLine(helpHint);
	}

	private string BuildHelpHint(string commandName)
	{
		CommandMetadata helpCommand = metadataContext.Commands.GetHelpCommand();

		if (helpCommand is not { IsEnabled: true })
			return null;

		bool commandExists = commandName != null && metadataContext.Commands.GetByName(commandName, cliSyntax.NameComparer) != null;

		if (commandExists)
		{
			string helpCommandLine = BuildCommandLine(Name, helpCommand.Name, commandName);
			return string.Format(Resources.UsageHint_CommandHelp, helpCommandLine);
		}
		else
		{
			string helpCommandLine = BuildCommandLine(Name, helpCommand.Name);
			return string.Format(Resources.UsageHint_Help, helpCommandLine);
		}
	}

	private static string BuildCommandLine(params string[] parts)
	{
		return string.Join(" ", parts.Where(x => !string.IsNullOrEmpty(x)));
	}

	protected virtual void OnUnhandledException(UnhandledApplicationExceptionEventArgs e)
	{
		UnhandledApplicationException?.Invoke(this, e);
	}

	/// <summary>
	/// Writes the exception that ended a run to the standard error, with its stack trace in Debug builds. The
	/// application builders report the failures that happen while building the application the same way.
	/// </summary>
	internal static void WriteUnhandledException(IConsoleOutput consoleOutput, Exception ex)
	{
#if DEBUG
		string text = ex.ToString();
#else
		string text = ex.Message;
#endif

		consoleOutput.Error.WriteLine(text, CustomConsole.ErrorColor);
	}

	protected virtual void OnEnded()
	{
		Ended?.Invoke(this, EventArgs.Empty);
	}
}