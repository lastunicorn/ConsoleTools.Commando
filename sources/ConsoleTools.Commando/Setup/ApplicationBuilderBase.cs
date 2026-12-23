using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Syntax;

namespace DustInTheWind.ConsoleTools.Commando.Setup;

/// <summary>
/// The setup of a Commando <see cref="Application"/>, shared by the application builders of the setup packages.
/// It collects the commands, the syntax and the handlers, then builds the application through a dependency
/// injection container. A setup package derives its builder from it and implements <see cref="BuildContainer"/>,
/// which registers the services in its container. The builder owns the container: <see cref="RunAsync"/> disposes
/// it when the run ends, and <see cref="DisposeAsync"/> disposes it after <see cref="Build"/>.
/// </summary>
/// <typeparam name="TBuilder">The derived builder, returned by each method so that the calls can be chained.</typeparam>
public abstract class ApplicationBuilderBase<TBuilder> : IAsyncDisposable
	where TBuilder : ApplicationBuilderBase<TBuilder>
{
	private readonly MetadataContext metadataContext;
	private ServiceRegistration syntaxRegistration;
	private EventHandler<UnhandledApplicationExceptionEventArgs> unhandledExceptionHandler;
	private EventHandler<UsageErrorEventArgs> usageErrorHandler;
	private UnknownArgumentHandling unknownArgumentHandling = UnknownArgumentHandling.Warn;
	private CultureInfo parsingCulture = CultureInfo.InvariantCulture;
	private readonly Dictionary<Type, IValueConverter> valueConverters = new();
	private IConsoleOutput consoleOutput = new SystemConsoleOutput();
	private bool isBuilt;
	private bool isDisposed;
	private BuiltContainer container;

	/// <summary>
	/// Initializes a new instance of the <see cref="ApplicationBuilderBase{TBuilder}"/> class, with the built-in
	/// commands, like help, already registered.
	/// </summary>
	protected ApplicationBuilderBase()
	{
		metadataContext = new MetadataContext();
		metadataContext.LoadFromAssemblyContaining<MetadataContext>();
	}

	/// <summary>
	/// Registers the commands and views found in the assembly returned by the specified provider.
	/// </summary>
	public TBuilder RegisterCommandsFrom(Func<Assembly> assemblyProvider)
	{
		if (assemblyProvider == null)
			throw new ArgumentNullException(nameof(assemblyProvider));

		Assembly assembly = assemblyProvider();
		metadataContext.LoadFrom(assembly);

		return (TBuilder)this;
	}

	/// <summary>
	/// Registers the commands and views found in the assemblies returned by the specified provider.
	/// </summary>
	public TBuilder RegisterCommandsFrom(Func<IEnumerable<Assembly>> assemblyProvider)
	{
		if (assemblyProvider == null)
			throw new ArgumentNullException(nameof(assemblyProvider));

		Assembly[] assemblies = assemblyProvider().ToArray();
		metadataContext.LoadFrom(assemblies);

		return (TBuilder)this;
	}

	/// <summary>
	/// Registers the commands and views found in the specified assemblies.
	/// </summary>
	public TBuilder RegisterCommandsFrom(params Assembly[] assemblies)
	{
		metadataContext.LoadFrom(assemblies);

		return (TBuilder)this;
	}

	/// <summary>
	/// Registers the commands and views found in the assembly that contains the specified type.
	/// </summary>
	public TBuilder RegisterCommandsFromAssemblyContaining(Type type)
	{
		if (type == null)
			throw new ArgumentNullException(nameof(type));

		metadataContext.LoadFrom(type.Assembly);

		return (TBuilder)this;
	}

	/// <summary>
	/// Registers the commands and views found in the assembly that contains the type <typeparamref name="T"/>.
	/// </summary>
	/// <typeparam name="T">A type of the assembly, like one of its commands.</typeparam>
	public TBuilder RegisterCommandsFromAssemblyContaining<T>()
	{
		metadataContext.LoadFrom(typeof(T).Assembly);

		return (TBuilder)this;
	}

	/// <summary>
	/// Registers the commands and views found in the assembly that calls this method.
	/// </summary>
	[MethodImpl(MethodImplOptions.NoInlining)]
	public TBuilder RegisterCommandsFromCurrentAssembly()
	{
		Assembly assembly = Assembly.GetCallingAssembly();
		metadataContext.LoadFrom(assembly);

		return (TBuilder)this;
	}

	/// <summary>
	/// Registers the commands and views found in the entry assembly of the process.
	/// </summary>
	public TBuilder RegisterCommandsFromEntryAssembly()
	{
		Assembly assembly = Assembly.GetEntryAssembly();
		metadataContext.LoadFrom(assembly);

		return (TBuilder)this;
	}

	/// <summary>
	/// Replaces the default command line syntax, a <see cref="PosixSyntax"/>, with the specified one, which can be
	/// created with its options: <c>UseSyntax(new WindowsSyntax(new WindowsSyntaxOptions { AcceptPosixForms = true }))</c>.
	/// The application and the help command use this same instance.
	/// </summary>
	public TBuilder UseSyntax(ICliSyntax syntax)
	{
		if (syntax == null)
			throw new ArgumentNullException(nameof(syntax));

		syntaxRegistration = ServiceRegistration.ForInstance(typeof(ICliSyntax), syntax);

		return (TBuilder)this;
	}

	/// <summary>
	/// Replaces the default command line syntax, a <see cref="PosixSyntax"/>, with one created by the dependency
	/// injection container, which resolves the parameters of its constructor. It is created once: the application
	/// and the help command use the same instance.
	/// </summary>
	/// <typeparam name="TSyntax">The type of the syntax.</typeparam>
	public TBuilder UseSyntax<TSyntax>()
		where TSyntax : class, ICliSyntax
	{
		syntaxRegistration = CommandoServices.CreateSyntaxRegistration(typeof(TSyntax));

		return (TBuilder)this;
	}

	/// <summary>
	/// Replaces the default command line syntax, a <see cref="PosixSyntax"/>, with one of the specified type, created
	/// by the dependency injection container, which resolves the parameters of its constructor. It is created once: the
	/// application and the help command use the same instance. It serves a type known only at run time, like one read
	/// from the configuration: <see cref="UseSyntax{TSyntax}"/> checks the type when the application is compiled.
	/// </summary>
	/// <param name="syntaxType">The type of the syntax: a non-abstract class that implements <see cref="ICliSyntax"/>.</param>
	/// <exception cref="ArgumentNullException"><paramref name="syntaxType"/> is <c>null</c>.</exception>
	/// <exception cref="ArgumentException"><paramref name="syntaxType"/> is abstract, or does not implement <see cref="ICliSyntax"/>.</exception>
	public TBuilder UseSyntax(Type syntaxType)
	{
		if (syntaxType == null)
			throw new ArgumentNullException(nameof(syntaxType));

		syntaxRegistration = CommandoServices.CreateSyntaxRegistration(syntaxType);

		return (TBuilder)this;
	}

	/// <summary>
	/// Sets the culture in which the values typed on the command line are read, like the decimal separator of a
	/// number or the order of the parts of a date. By default, the invariant culture, so that a command line means the
	/// same on every machine: <c>--price 1.5</c>, <c>--date 2026-01-15</c>. An interactive tool that wants the formats
	/// of its user can pass <see cref="CultureInfo.CurrentCulture"/>.
	/// </summary>
	public TBuilder UseParsingCulture(CultureInfo culture)
	{
		parsingCulture = culture ?? throw new ArgumentNullException(nameof(culture));

		return (TBuilder)this;
	}

	/// <summary>
	/// Adds a converter for the values of the type <typeparamref name="T"/>, written as a function that receives the
	/// value, as typed, and the parsing culture: <c>AddValueConverter((value, culture) => Money.Parse(value, culture))</c>.
	/// See <see cref="AddValueConverter(Type, IValueConverter)"/>.
	/// </summary>
	/// <exception cref="ArgumentException"><typeparamref name="T"/> is a collection type.</exception>
	public TBuilder AddValueConverter<T>(Func<string, CultureInfo, T> convert)
	{
		if (convert == null)
			throw new ArgumentNullException(nameof(convert));

		return AddValueConverter(typeof(T), new DelegateValueConverter<T>(convert));
	}

	/// <summary>
	/// Adds a converter for the values of the specified type, for a type that Commando cannot convert by itself, or
	/// that it converts in another way. It also converts the nullable form of the type and the elements of the
	/// collections of it, and it replaces the built-in conversion of the type, like the one of <see cref="DateTime"/>.
	/// A second converter for the same type replaces the first one. A single parameter can have a converter of its
	/// own instead, given by <see cref="CommandParameterAttribute.Converter"/>.
	/// </summary>
	/// <exception cref="ArgumentException"><paramref name="type"/> is a collection type, whose elements are converted one by one.</exception>
	public TBuilder AddValueConverter(Type type, IValueConverter converter)
	{
		ValueConverter.CheckConvertedType(type, nameof(type));
		valueConverters[type] = converter ?? throw new ArgumentNullException(nameof(converter));

		return (TBuilder)this;
	}

	/// <summary>
	/// Replaces the console of the process, a <see cref="SystemConsoleOutput"/>, as the output to which the application
	/// writes its errors and its warnings, like a <see cref="TextWriterConsoleOutput"/> that captures them in a test.
	/// </summary>
	public TBuilder UseConsoleOutput(IConsoleOutput consoleOutput)
	{
		this.consoleOutput = consoleOutput ?? throw new ArgumentNullException(nameof(consoleOutput));

		return (TBuilder)this;
	}

	/// <summary>
	/// Sets the handler called when a run fails because of an exception that is not a usage error, like one thrown by
	/// a command, and, with <see cref="RunAsync"/>, when building the application or disposing the container fails.
	/// The handler can set <see cref="UnhandledApplicationExceptionEventArgs.IsHandled"/> to stop Commando from writing
	/// the error, and <see cref="UnhandledApplicationExceptionEventArgs.ExitCode"/> to choose the exit code.
	/// </summary>
	public TBuilder HandleExceptions(EventHandler<UnhandledApplicationExceptionEventArgs> eventHandler)
	{
		unhandledExceptionHandler = eventHandler;

		return (TBuilder)this;
	}

	/// <summary>
	/// Sets the handler called when a run fails because of a mistake on the command line, like an unknown command, a
	/// missing parameter or an invalid value. The handler can set <see cref="UsageErrorEventArgs.IsHandled"/> to report
	/// the error in its own words, and <see cref="UsageErrorEventArgs.ExitCode"/> to choose the exit code.
	/// </summary>
	public TBuilder HandleUsageErrors(EventHandler<UsageErrorEventArgs> eventHandler)
	{
		usageErrorHandler = eventHandler;

		return (TBuilder)this;
	}

	/// <summary>
	/// Sets what the application does with the arguments that no parameter of the command uses, like a misspelled
	/// option: write a warning for each one and run the command (<see cref="UnknownArgumentHandling.Warn"/>, the
	/// default), report a usage error that suggests the closest option and not run the command
	/// (<see cref="UnknownArgumentHandling.Error"/>), or ignore them (<see cref="UnknownArgumentHandling.Ignore"/>).
	/// </summary>
	/// <exception cref="ArgumentOutOfRangeException"><paramref name="handling"/> is not one of the values of <see cref="UnknownArgumentHandling"/>.</exception>
	public TBuilder HandleUnknownArguments(UnknownArgumentHandling handling)
	{
		if (!Enum.IsDefined(handling))
			throw new ArgumentOutOfRangeException(nameof(handling), handling, "Unknown way of handling the unknown arguments.");

		unknownArgumentHandling = handling;

		return (TBuilder)this;
	}

	/// <summary>
	/// Builds the application, runs it, then disposes the dependency injection container, and with it the services
	/// that it created, like the disposable singletons of the application. The container is disposed whether the run
	/// succeeded or failed, after the <see cref="Application.Ended"/> event.
	/// A failure while building the application, like an exception thrown by a service of the application, ends the
	/// run as an exception thrown by a command does: it reaches the handler set by <see cref="HandleExceptions"/>, and
	/// the run exits with code 1.
	/// A failure while disposing the container reaches the same handler, once the run is over. The run then exits with
	/// its own exit code when it is not 0, and with code 1 otherwise.
	/// </summary>
	/// <param name="args">The arguments of the command line.</param>
	/// <returns>The exit code of the run, as returned by <see cref="Application.RunAsync"/>.</returns>
	public async Task<int> RunAsync(string[] args)
	{
		int exitCode = 0;

		try
		{
			exitCode = await BuildAndRunAsync(args);
		}
		finally
		{
			exitCode = await DisposeContainerAsync(exitCode);
		}

		return exitCode;
	}

	private async Task<int> BuildAndRunAsync(string[] args)
	{
		Application application;

		try
		{
			application = Build();
		}
		catch (Exception ex)
		{
			return ReportFailure(ex, 1);
		}

		return await application.RunAsync(args);
	}

	/// <summary>
	/// Builds the dependency injection container and returns the <see cref="Application"/> created by it, with the
	/// handlers attached and the settings applied. No more commands can be registered after this call, and a builder builds a single
	/// application. The builder keeps the container: dispose the builder, with <see cref="DisposeAsync"/>, once the
	/// application has run, to dispose the container and the services that it created.
	/// </summary>
	/// <exception cref="InvalidOperationException">The application was already built.</exception>
	/// <exception cref="ObjectDisposedException">The builder is disposed.</exception>
	public Application Build()
	{
		if (isBuilt)
			throw new InvalidOperationException("The application was already built. A builder builds a single application.");

		ObjectDisposedException.ThrowIf(isDisposed, this);

		isBuilt = true;
		metadataContext.Freeze();

		ServiceRegistration actualSyntaxRegistration = syntaxRegistration ?? ServiceRegistration.ForInstance(typeof(ICliSyntax), new PosixSyntax());
		ValueConverter valueConverter = CreateValueConverter();
		IReadOnlyList<ServiceRegistration> registrations = CommandoServices.CreateRegistrations(metadataContext, actualSyntaxRegistration, valueConverter, consoleOutput);

		container = BuildContainer(registrations)
			?? throw new InvalidOperationException($"{nameof(BuildContainer)} returned no container.");

		if (container.Resolve(typeof(Application)) is not Application application)
			throw new InvalidOperationException("The dependency injection container did not create the application.");

		if (unhandledExceptionHandler != null)
			application.UnhandledApplicationException += unhandledExceptionHandler;

		if (usageErrorHandler != null)
			application.UsageError += usageErrorHandler;

		application.UnknownArgumentHandling = unknownArgumentHandling;

		return application;
	}

	private ValueConverter CreateValueConverter()
	{
		ValueConverterOptions options = new()
		{
			Culture = parsingCulture,
			Converters = valueConverters
		};

		return new ValueConverter(options);
	}

	/// <summary>
	/// Registers the services in the dependency injection container, builds it, and returns it as a
	/// <see cref="BuiltContainer"/>: a function that resolves a service from it, and one that disposes it. Commando
	/// resolves the <see cref="Application"/> through it, and disposes it when the run ends, or when the builder is
	/// disposed.
	/// </summary>
	/// <param name="registrations">
	/// The services of the application, in the order to register them. A service registered by the application
	/// itself, after them, replaces the Commando one in the containers in which the last registration wins.
	/// </param>
	protected abstract BuiltContainer BuildContainer(IReadOnlyList<ServiceRegistration> registrations);

	/// <summary>
	/// The failures that happen in the builder, outside <see cref="Application.RunAsync"/>, are reported as the
	/// application reports a failed run, through the same handler, with the builder as the sender.
	/// </summary>
	/// <param name="ex">The exception that ended the run.</param>
	/// <param name="exitCode">The exit code that the handler receives, and can change.</param>
	private int ReportFailure(Exception ex, int exitCode)
	{
		UnhandledApplicationExceptionEventArgs eventArgs = new(ex)
		{
			ExitCode = exitCode
		};

		unhandledExceptionHandler?.Invoke(this, eventArgs);

		if (!eventArgs.IsHandled)
			Application.WriteUnhandledException(consoleOutput, ex);

		Environment.ExitCode = eventArgs.ExitCode;
		return eventArgs.ExitCode;
	}

	/// <summary>
	/// The run is over, so a failure while disposing the container is reported like a failed run. It keeps the exit
	/// code of the run when it is not 0, so that a failed run keeps the exit code of its first failure.
	/// </summary>
	private async Task<int> DisposeContainerAsync(int exitCode)
	{
		try
		{
			await DisposeAsync();
			return exitCode;
		}
		catch (Exception ex)
		{
			int failureExitCode = exitCode == 0 ? 1 : exitCode;
			return ReportFailure(ex, failureExitCode);
		}
	}

	/// <summary>
	/// Disposes the dependency injection container, and with it the services that it created, like the disposable
	/// singletons of the application. <see cref="RunAsync"/> does it when the run ends. After <see cref="Build"/>,
	/// dispose the builder once the application has run: <c>await using ApplicationBuilder builder = ...</c>. A builder
	/// that was not built has no container to dispose. The later calls do nothing.
	/// </summary>
	public async ValueTask DisposeAsync()
	{
		isDisposed = true;

		if (container != null)
			await container.DisposeAsync();
	}
}