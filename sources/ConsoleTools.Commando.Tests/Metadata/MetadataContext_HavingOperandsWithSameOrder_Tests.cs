using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Metadata;

/// <summary>
/// Two operands with the same order: the second one could never be bound.
/// </summary>
public class MetadataContext_HavingOperandsWithSameOrder_Tests
{
	private readonly Exception exception;

	public MetadataContext_HavingOperandsWithSameOrder_Tests()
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
	public void WhenFrozen_ThenTheErrorNamesTheClassAndTheOperands()
	{
		exception.As<CommandDeclarationException>().Errors.Should().Equal(
			$"{typeof(CopyCommand).FullName}: the operands Source and Destination have the same Order, 1.");
	}

	[NamedCommand("copy")]
	private class CopyCommand : IConsoleCommand
	{
		[AnonymousParameter(Order = 1)]
		public string Source { get; set; }

		[AnonymousParameter(Order = 1)]
		public string Destination { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}