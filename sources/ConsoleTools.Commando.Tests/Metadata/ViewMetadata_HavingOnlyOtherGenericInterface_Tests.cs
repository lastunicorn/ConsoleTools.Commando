using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Metadata;

/// <summary>
/// A class whose only generic interface takes the view model, like <see cref="IEquatable{T}"/>, is not a view.
/// </summary>
public class ViewMetadata_HavingOnlyOtherGenericInterface_Tests
{
	private readonly ViewMetadata viewMetadata = new(typeof(PriceComparer));

	[Fact]
	public void WhenInspected_ThenItIsNotAView()
	{
		viewMetadata.IsViewType().Should().BeFalse();
	}

	[Fact]
	public void WhenInspected_ThenItIsNotAViewForTheTypeArgumentOfTheInterface()
	{
		viewMetadata.IsViewFor(typeof(PriceViewModel)).Should().BeFalse();
	}

	private class PriceComparer : IEquatable<PriceViewModel>
	{
		public bool Equals(PriceViewModel other)
		{
			return false;
		}
	}

	private class PriceViewModel
	{
	}
}