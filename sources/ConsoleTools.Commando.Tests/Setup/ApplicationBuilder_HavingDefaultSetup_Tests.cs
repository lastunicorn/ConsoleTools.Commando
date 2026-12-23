using System.Globalization;
using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Execution;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Setup;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

public class ApplicationBuilder_HavingDefaultSetup_Tests
{
	private readonly ApplicationBuilderStub applicationBuilder = new();
	private readonly Application application;

	public ApplicationBuilder_HavingDefaultSetup_Tests()
	{
		application = applicationBuilder.Build();
	}

	[Fact]
	public void WhenBuilt_ThenTheApplicationIsTheOneCreatedByTheContainer()
	{
		object containerApplication = applicationBuilder.Container.Resolve(typeof(Application));
		application.Should().BeSameAs(containerApplication);
	}

	[Fact]
	public void WhenBuilt_ThenTheApplicationIsASingleton()
	{
		ServiceRegistration registration = GetRegistration(typeof(Application));
		registration.Lifetime.Should().Be(RegistrationLifetime.Singleton);
	}

	private ServiceRegistration GetRegistration(Type serviceType)
	{
		return applicationBuilder.Registrations.Single(x => x.ServiceType == serviceType);
	}

	[Fact]
	public void WhenBuilt_ThenTheSyntaxIsAPosixSyntaxInstance()
	{
		ServiceRegistration registration = GetRegistration(typeof(ICliSyntax));
		registration.Instance.Should().BeOfType<PosixSyntax>();
	}

	[Fact]
	public void WhenBuilt_ThenTheConsoleOutputIsTheConsoleOfTheProcess()
	{
		ServiceRegistration registration = GetRegistration(typeof(IConsoleOutput));
		registration.Instance.Should().BeOfType<SystemConsoleOutput>();
	}

	[Fact]
	public void WhenBuilt_ThenTheUnknownArgumentsAreWarnings()
	{
		application.UnknownArgumentHandling.Should().Be(UnknownArgumentHandling.Warn);
	}

	[Fact]
	public void WhenBuilt_ThenTheValuesAreReadInTheInvariantCulture()
	{
		ValueConverter valueConverter = (ValueConverter)applicationBuilder.Container.Resolve(typeof(ValueConverter));
		valueConverter.Culture.Should().Be(CultureInfo.InvariantCulture);
	}

	[Fact]
	public void WhenBuilt_ThenTheMetadataIsFrozen()
	{
		MetadataContext metadataContext = GetMetadataContext();

		Action action = () => metadataContext.LoadFrom(typeof(Application).Assembly);

		action.Should().Throw<ObjectFrozenException>();
	}

	private MetadataContext GetMetadataContext()
	{
		return (MetadataContext)applicationBuilder.Container.Resolve(typeof(MetadataContext));
	}

	[Fact]
	public void WhenBuilt_ThenTheBuiltInHelpCommandIsATransientService()
	{
		Type helpCommandType = GetMetadataContext().Commands.GetHelpCommand().Type;

		ServiceRegistration registration = GetRegistration(helpCommandType);

		registration.ImplementationType.Should().Be(helpCommandType);
		registration.Lifetime.Should().Be(RegistrationLifetime.Transient);
	}

	[Fact]
	public void WhenBuilt_ThenEachViewIsATransientService()
	{
		List<Type> viewTypes = GetMetadataContext().Views.GetViewTypes().ToList();

		IEnumerable<ServiceRegistration> viewRegistrations = applicationBuilder.Registrations
			.Where(x => viewTypes.Contains(x.ServiceType));

		viewRegistrations.Should().HaveCount(viewTypes.Count)
			.And.OnlyContain(x => x.ImplementationType == x.ServiceType && x.Lifetime == RegistrationLifetime.Transient);
	}

	[Fact]
	public void WhenBuilt_ThenTheCommandFactoryCreatesTheCommandsThroughTheContainer()
	{
		CommandMetadata helpCommand = GetMetadataContext().Commands.GetHelpCommand();
		ICommandFactory commandFactory = (ICommandFactory)applicationBuilder.Container.Resolve(typeof(ICommandFactory));

		object command = commandFactory.CreateCommand(helpCommand);

		command.Should().BeOfType(helpCommand.Type);
	}

	[Fact]
	public void WhenBuilt_ThenTheCommandFactoryCreatesTheViewsThroughTheContainer()
	{
		Type viewType = GetMetadataContext().Views.GetViewTypes().First();
		ICommandFactory commandFactory = (ICommandFactory)applicationBuilder.Container.Resolve(typeof(ICommandFactory));

		object view = commandFactory.CreateView(viewType);

		view.Should().BeOfType(viewType);
	}
}