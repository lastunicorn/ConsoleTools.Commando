using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Metadata;

/// <summary>
/// A generic class definition, like a base class for commands that is not abstract, cannot be created, so it is not
/// a command. A class derived from it is.
/// </summary>
public class CommandMetadata_HavingGenericClass_Tests
{
	[Fact]
	public void WhenCreatedForTheGenericClass_ThenItIsNotACommand()
	{
		CommandMetadata commandMetadata = new(typeof(ListCommand<>));
		commandMetadata.CommandKind.Should().Be(CommandKind.None);
	}

	[Fact]
	public void WhenCreatedForTheDerivedClass_ThenItIsACommand()
	{
		CommandMetadata commandMetadata = new(typeof(ListPricesCommand));
		commandMetadata.CommandKind.Should().Be(CommandKind.WithViewModel);
	}

	private class ListCommand<TItem> : IConsoleCommand<List<TItem>>
	{
		public Task<List<TItem>> Execute()
		{
			return Task.FromResult(new List<TItem>());
		}
	}

	[NamedCommand("prices")]
	private class ListPricesCommand : ListCommand<decimal>
	{
	}
}