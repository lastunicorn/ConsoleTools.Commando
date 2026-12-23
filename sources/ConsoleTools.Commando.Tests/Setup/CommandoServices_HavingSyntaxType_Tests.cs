using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Setup;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

/// <summary>
/// The registrations for the setups that register Commando into an existing container.
/// </summary>
public class CommandoServices_HavingSyntaxType_Tests
{
	private readonly IReadOnlyList<ServiceRegistration> registrations;

	public CommandoServices_HavingSyntaxType_Tests()
	{
		registrations = CommandoServices.CreateRegistrations(typeof(WindowsSyntax));
	}

	[Fact]
	public void WhenCreated_ThenTheSyntaxIsASingletonOfThatType()
	{
		ServiceRegistration registration = registrations.Single(x => x.ServiceType == typeof(ICliSyntax));

		registration.ImplementationType.Should().Be<WindowsSyntax>();
		registration.Lifetime.Should().Be(RegistrationLifetime.Singleton);
	}

	[Fact]
	public void WhenCreated_ThenTheConsoleOutputIsTheConsoleOfTheProcess()
	{
		ServiceRegistration registration = registrations.Single(x => x.ServiceType == typeof(IConsoleOutput));
		registration.Instance.Should().BeOfType<SystemConsoleOutput>();
	}

	[Fact]
	public void WhenCreated_ThenTheMetadataHoldsTheBuiltInHelpCommand()
	{
		MetadataContext metadataContext = GetMetadataContext();
		metadataContext.Commands.GetHelpCommand().Should().NotBeNull();
	}

	private MetadataContext GetMetadataContext()
	{
		return (MetadataContext)registrations.Single(x => x.ServiceType == typeof(MetadataContext)).Instance;
	}

	[Fact]
	public void WhenCreated_ThenTheMetadataIsFrozen()
	{
		MetadataContext metadataContext = GetMetadataContext();

		Action action = () => metadataContext.LoadFrom(typeof(Application).Assembly);

		action.Should().Throw<ObjectFrozenException>();
	}

	[Fact]
	public void WhenCreated_ThenAContainerWithOnlyTheseRegistrationsCreatesTheApplication()
	{
		ContainerStub container = new(registrations, null, null);

		object application = container.Resolve(typeof(Application));

		application.Should().BeOfType<Application>();
	}
}