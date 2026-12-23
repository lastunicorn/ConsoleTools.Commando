using System.Reflection;
using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Execution;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;

namespace DustInTheWind.ConsoleTools.Commando.Setup;

/// <summary>
/// The services of a Commando application, as registrations for a dependency injection container.
/// </summary>
public static class CommandoServices
{
	/// <summary>
	/// Creates the registrations of the Commando services, of the built-in commands, like help, and of the commands
	/// and views found in the specified assemblies, with the specified command line syntax. It serves the setups
	/// that register Commando into an existing container. The setups that build the container themselves derive
	/// from <see cref="ApplicationBuilderBase{TBuilder}"/> instead.
	/// </summary>
	/// <remarks>
	/// The values of the command line are read in the invariant culture. To choose another one, register a
	/// <see cref="ValueConverter"/> with its <see cref="ValueConverterOptions"/> after these registrations. The
	/// application writes to the console of the process, a <see cref="SystemConsoleOutput"/>. To write elsewhere,
	/// register another <see cref="IConsoleOutput"/> after them.
	/// </remarks>
	/// <param name="syntaxType">
	/// The command line syntax: a class that implements <see cref="ICliSyntax"/>. The container creates it once, as a
	/// <see cref="RegistrationLifetime.Singleton"/>.
	/// </param>
	/// <param name="assemblies">The assemblies that contain the commands and the views of the application.</param>
	/// <exception cref="ArgumentException"><paramref name="syntaxType"/> does not implement <see cref="ICliSyntax"/>.</exception>
	public static IReadOnlyList<ServiceRegistration> CreateRegistrations(Type syntaxType, params Assembly[] assemblies)
	{
		ServiceRegistration syntaxRegistration = CreateSyntaxRegistration(syntaxType);

		MetadataContext metadataContext = new();
		metadataContext.LoadFromAssemblyContaining<MetadataContext>();
		metadataContext.LoadFrom(assemblies);
		metadataContext.Freeze();

		return CreateRegistrations(metadataContext, syntaxRegistration, new ValueConverter(), new SystemConsoleOutput());
	}

	internal static ServiceRegistration CreateSyntaxRegistration(Type syntaxType)
	{
		if (syntaxType == null)
			throw new ArgumentNullException(nameof(syntaxType));

		bool isSyntax = typeof(ICliSyntax).IsAssignableFrom(syntaxType) && !syntaxType.IsAbstract;

		if (!isSyntax)
		{
			string message = $"Type {syntaxType.FullName} is not a command line syntax. A syntax is a non-abstract class that implements the {typeof(ICliSyntax).FullName} interface.";
			throw new ArgumentException(message, nameof(syntaxType));
		}

		return ServiceRegistration.ForType(typeof(ICliSyntax), syntaxType, RegistrationLifetime.Singleton);
	}

	/// <summary>
	/// The application, the syntax, the metadata, the value converter and the console output are singletons, so that
	/// the help command, which receives them too, works with the same ones. The commands and the views are created
	/// for each run.
	/// </summary>
	internal static IReadOnlyList<ServiceRegistration> CreateRegistrations(MetadataContext metadataContext, ServiceRegistration syntaxRegistration, ValueConverter valueConverter, IConsoleOutput consoleOutput)
	{
		List<ServiceRegistration> registrations =
		[
			syntaxRegistration,
			ServiceRegistration.ForInstance(typeof(MetadataContext), metadataContext),
			ServiceRegistration.ForType(typeof(Application), typeof(Application), RegistrationLifetime.Singleton),
			ServiceRegistration.ForType(typeof(CommandResolver), typeof(CommandResolver), RegistrationLifetime.Transient),
			ServiceRegistration.ForInstance(typeof(ValueConverter), valueConverter),
			ServiceRegistration.ForInstance(typeof(IConsoleOutput), consoleOutput),
			ServiceRegistration.ForType(typeof(CommandExecutor), typeof(CommandExecutor), RegistrationLifetime.Transient),
			ServiceRegistration.ForFactory(typeof(ICommandFactory), resolve => new ContainerCommandFactory(resolve), RegistrationLifetime.Transient),
			ServiceRegistration.ForType(typeof(EnhancedConsole), typeof(EnhancedConsole), RegistrationLifetime.Transient)
		];

		foreach (Type type in metadataContext.Commands.GetCommandTypes())
			registrations.Add(ServiceRegistration.ForType(type, type, RegistrationLifetime.Transient));

		foreach (Type type in metadataContext.Views.GetViewTypes())
			registrations.Add(ServiceRegistration.ForType(type, type, RegistrationLifetime.Transient));

		return registrations;
	}
}