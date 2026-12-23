using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Setup;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

/// <summary>
/// The builder loads the built-in commands by itself. Registering their assembly again loads them once.
/// </summary>
public class ApplicationBuilder_HavingCommandoAssemblyRegisteredAgain_Tests
{
	private readonly ApplicationBuilderStub applicationBuilder;

	public ApplicationBuilder_HavingCommandoAssemblyRegisteredAgain_Tests()
	{
		applicationBuilder = new ApplicationBuilderStub()
			.RegisterCommandsFromAssemblyContaining(typeof(Application));

		applicationBuilder.Build();
	}

	[Fact]
	public void WhenBuilt_ThenTheHelpCommandIsLoadedOnce()
	{
		MetadataContext metadataContext = (MetadataContext)applicationBuilder.Container.Resolve(typeof(MetadataContext));

		IEnumerable<CommandMetadata> helpCommands = metadataContext.Commands.Where(x => x.IsHelpCommand);

		helpCommands.Should().ContainSingle();
	}

	[Fact]
	public void WhenBuilt_ThenEachServiceIsRegisteredOnce()
	{
		IEnumerable<Type> serviceTypes = applicationBuilder.Registrations.Select(x => x.ServiceType);
		serviceTypes.Should().OnlyHaveUniqueItems();
	}
}