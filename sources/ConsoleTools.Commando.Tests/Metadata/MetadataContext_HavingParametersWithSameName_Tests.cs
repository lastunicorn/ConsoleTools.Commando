using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Metadata;

/// <summary>
/// Two parameters with the same name: the second one could never be bound by its name.
/// </summary>
public class MetadataContext_HavingParametersWithSameName_Tests
{
	private readonly MetadataContext metadataContext = new();
	private readonly Exception exception;

	public MetadataContext_HavingParametersWithSameName_Tests()
	{
		metadataContext.Commands.Add(new CommandMetadata(typeof(PriceCommand)));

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
			$"{typeof(PriceCommand).FullName}: the properties Value and Amount have the same name \"value\".");
	}

	[Fact]
	public void WhenFrozen_ThenTheMessageListsTheError()
	{
		exception.Message.Should().Be(
			"The commands are declared with mistakes:" + Environment.NewLine +
			$"- {typeof(PriceCommand).FullName}: the properties Value and Amount have the same name \"value\".");
	}

	[Fact]
	public void WhenFrozen_ThenTheMetadataIsNotFrozen()
	{
		metadataContext.Commands.IsFrozen.Should().BeFalse();
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand
	{
		[NamedParameter("value")]
		public int Value { get; set; }

		[NamedParameter("value", ShortName = 'a')]
		public int Amount { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}