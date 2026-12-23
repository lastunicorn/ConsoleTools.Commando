using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Metadata;

/// <summary>
/// A view that implements another generic interface before <see cref="IView{TViewModel}"/>. Only the
/// <see cref="IView{TViewModel}"/> interfaces count.
/// </summary>
public class ViewMetadata_HavingOtherGenericInterface_Tests
{
	private readonly ViewMetadata viewMetadata = new(typeof(PriceView));

	[Fact]
	public void WhenInspected_ThenItIsAView()
	{
		viewMetadata.IsViewType().Should().BeTrue();
	}

	[Fact]
	public void WhenInspected_ThenItIsAViewForItsViewModel()
	{
		viewMetadata.IsViewFor(typeof(PriceViewModel)).Should().BeTrue();
	}

	[Fact]
	public void WhenInspected_ThenItIsNotAViewForTheTypeArgumentOfTheOtherInterface()
	{
		viewMetadata.IsViewFor(typeof(string)).Should().BeFalse();
	}

	private class PriceView : IComparable<string>, IView<PriceViewModel>
	{
		public int CompareTo(string other)
		{
			return 0;
		}

		public void Display(PriceViewModel viewModel)
		{
		}
	}

	private class PriceViewModel
	{
	}
}