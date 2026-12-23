using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Metadata;

public class ViewMetadata_HavingTwoViewModels_Tests
{
	private readonly ViewMetadata viewMetadata = new(typeof(PriceView));

	[Fact]
	public void WhenInspected_ThenItIsAView()
	{
		viewMetadata.IsViewType().Should().BeTrue();
	}

	[Fact]
	public void WhenInspected_ThenItIsAViewForTheFirstViewModel()
	{
		viewMetadata.IsViewFor(typeof(PriceViewModel)).Should().BeTrue();
	}

	[Fact]
	public void WhenInspected_ThenItIsAViewForTheSecondViewModel()
	{
		viewMetadata.IsViewFor(typeof(CurrencyViewModel)).Should().BeTrue();
	}

	private class PriceView : IView<PriceViewModel>, IView<CurrencyViewModel>
	{
		public void Display(PriceViewModel viewModel)
		{
		}

		public void Display(CurrencyViewModel viewModel)
		{
		}
	}

	private class PriceViewModel
	{
	}

	private class CurrencyViewModel
	{
	}
}