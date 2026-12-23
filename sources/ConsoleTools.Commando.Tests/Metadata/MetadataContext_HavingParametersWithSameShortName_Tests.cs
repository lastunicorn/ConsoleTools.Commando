using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Metadata;

public class MetadataContext_HavingParametersWithSameShortName_Tests
{
	private readonly Exception exception;

	public MetadataContext_HavingParametersWithSameShortName_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(CopyCommand)));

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
	public void WhenFrozen_ThenTheErrorNamesTheClassAndTheProperties()
	{
		exception.As<CommandDeclarationException>().Errors.Should().Equal(
			$"{typeof(CopyCommand).FullName}: the properties Force, Follow and Fast have the same short name 'f'.");
	}

	[NamedCommand("copy")]
	private class CopyCommand : IConsoleCommand
	{
		[NamedParameter("force", ShortName = 'f', IsMandatory = false)]
		public bool Force { get; set; }

		[NamedParameter("follow", ShortName = 'f', IsMandatory = false)]
		public bool Follow { get; set; }

		[NamedParameter("fast", ShortName = 'f', IsMandatory = false)]
		public bool Fast { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}