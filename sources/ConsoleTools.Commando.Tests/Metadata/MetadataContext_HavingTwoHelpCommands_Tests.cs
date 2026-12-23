using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Metadata;

/// <summary>
/// Two help commands of the application: it is not known which one to run for an empty command line or for the help
/// option.
/// </summary>
public class MetadataContext_HavingTwoHelpCommands_Tests
{
	private readonly Exception exception;

	public MetadataContext_HavingTwoHelpCommands_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.LoadFromAssemblyContaining<MetadataContext>();
		metadataContext.Commands.Add(new CommandMetadata(typeof(HelpCommand)));
		metadataContext.Commands.Add(new CommandMetadata(typeof(ManualCommand)));

		try
		{
			metadataContext.Freeze();
		}
		catch (Exception ex)
		{
			exception = ex;
		}
	}

	[Fact]
	public void WhenFrozen_ThenCommandDeclarationExceptionIsThrown()
	{
		exception.Should().BeOfType<CommandDeclarationException>();
	}

	[Fact]
	public void WhenFrozen_ThenTheErrorNamesTheTwoClassesOfTheApplication()
	{
		exception.As<CommandDeclarationException>().Errors.Should().Equal(
			$"Several classes are declared as the help command: {typeof(HelpCommand).FullName}, {typeof(ManualCommand).FullName}. Declare a single class with [HelpCommand].");
	}

	[HelpCommand("help")]
	private class HelpCommand : IConsoleCommand
	{
		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	[HelpCommand("manual")]
	private class ManualCommand : IConsoleCommand
	{
		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}