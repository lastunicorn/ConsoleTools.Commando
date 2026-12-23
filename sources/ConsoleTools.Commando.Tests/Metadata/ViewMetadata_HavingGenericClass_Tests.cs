using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Metadata;

/// <summary>
/// A generic class definition, like a base class for views that is not abstract, cannot be created, so it is not a
/// view. A class derived from it is.
/// </summary>
public class ViewMetadata_HavingGenericClass_Tests
{
	[Fact]
	public void WhenInspectingTheGenericClass_ThenItIsNotAView()
	{
		ViewMetadata viewMetadata = new(typeof(TableView<>));
		viewMetadata.IsViewType().Should().BeFalse();
	}

	[Fact]
	public void WhenInspectingTheDerivedClass_ThenItIsAView()
	{
		ViewMetadata viewMetadata = new(typeof(PricesView));
		viewMetadata.IsViewType().Should().BeTrue();
	}

	private class TableView<TViewModel> : IView<TViewModel>
	{
		public void Display(TViewModel viewModel)
		{
		}
	}

	private class PricesView : TableView<PricesViewModel>
	{
	}

	private class PricesViewModel
	{
	}
}