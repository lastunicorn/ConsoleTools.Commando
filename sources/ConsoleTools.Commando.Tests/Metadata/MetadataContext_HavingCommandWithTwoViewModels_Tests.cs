using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Metadata;

/// <summary>
/// A command that implements <see cref="IConsoleCommand{TViewModel}"/> twice has two Execute methods, and it is not
/// known which one to run.
/// </summary>
public class MetadataContext_HavingCommandWithTwoViewModels_Tests
{
	private readonly Exception exception;

	public MetadataContext_HavingCommandWithTwoViewModels_Tests()
	{
		MetadataContext metadataContext = new();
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
	public void WhenFrozen_ThenTheErrorNamesTheClassAndTheViewModels()
	{
		exception.As<CommandDeclarationException>().Errors.Should().Equal(
			$"{typeof(PriceCommand).FullName}: the class implements IConsoleCommand<T> for several view models, PriceViewModel, CurrencyViewModel. A command returns a single view model.");
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand<PriceViewModel>, IConsoleCommand<CurrencyViewModel>
	{
		Task<PriceViewModel> IConsoleCommand<PriceViewModel>.Execute()
		{
			return Task.FromResult(new PriceViewModel());
		}

		Task<CurrencyViewModel> IConsoleCommand<CurrencyViewModel>.Execute()
		{
			return Task.FromResult(new CurrencyViewModel());
		}
	}

	private class PriceViewModel
	{
	}

	private class CurrencyViewModel
	{
	}
}