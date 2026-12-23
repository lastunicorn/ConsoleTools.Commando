using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Metadata;

/// <summary>
/// An operand whose order is not set has the order 0. The operands are counted from 1, so it could never be bound.
/// </summary>
public class MetadataContext_HavingOperandWithoutOrder_Tests
{
	private readonly Exception exception;

	public MetadataContext_HavingOperandWithoutOrder_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(ReadCommand)));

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
	public void WhenFrozen_ThenTheErrorsNameTheClassAndTheOperands()
	{
		exception.As<CommandDeclarationException>().Errors.Should().Equal(
			$"{typeof(ReadCommand).FullName}: the operand FilePath has no Order. Set its Order to its position among the operands, starting at 1.",
			$"{typeof(ReadCommand).FullName}: the operand Encoding has the Order -1. Set its Order to its position among the operands, starting at 1.");
	}

	[NamedCommand("read")]
	private class ReadCommand : IConsoleCommand
	{
		[AnonymousParameter(DisplayName = "file path")]
		public string FilePath { get; set; }

		[AnonymousParameter(Order = -1, IsMandatory = false)]
		public string Encoding { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}