using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Metadata;

/// <summary>
/// The setup always loads the built-in help command. A help command of the application replaces it.
/// </summary>
public class MetadataContext_HavingHelpCommandOfTheApplication_Tests
{
	private readonly MetadataContext metadataContext = new();

	public MetadataContext_HavingHelpCommandOfTheApplication_Tests()
	{
		metadataContext.LoadFromAssemblyContaining<MetadataContext>();
		metadataContext.Commands.Add(new CommandMetadata(typeof(ManualCommand)));

		metadataContext.Freeze();
	}

	[Fact]
	public void WhenFrozen_ThenTheHelpCommandIsTheOneOfTheApplication()
	{
		CommandMetadata helpCommand = metadataContext.Commands.GetHelpCommand();
		helpCommand.Type.Should().Be(typeof(ManualCommand));
	}

	[Fact]
	public void WhenFrozen_ThenTheBuiltInHelpCommandIsRemoved()
	{
		IEnumerable<CommandMetadata> helpCommands = metadataContext.Commands.Where(x => x.IsHelpCommand);
		helpCommands.Should().ContainSingle();
	}

	[Fact]
	public void WhenFrozen_ThenNoOtherCommandNamedHelpIsLeft()
	{
		IEnumerable<CommandMetadata> commandsNamedHelp = metadataContext.Commands.GetAllByName("help");
		commandsNamedHelp.Should().BeEmpty();
	}

	[Fact]
	public void WhenFrozenAgain_ThenNothingIsThrown()
	{
		Action action = () => metadataContext.Freeze();
		action.Should().NotThrow();
	}

	[HelpCommand("manual")]
	private class ManualCommand : IConsoleCommand
	{
		[AnonymousParameter(Order = 1, IsMandatory = false)]
		public string CommandName { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}