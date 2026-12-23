using DustInTheWind.ConsoleTools.Commando.Setup;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

public class BuiltContainer_HavingBeenDisposed_Tests : IAsyncLifetime
{
	private BuiltContainer builtContainer;
	private int disposeCount;

	public async ValueTask InitializeAsync()
	{
		builtContainer = new BuiltContainer(_ => new object(), Dispose);
		await builtContainer.DisposeAsync();
	}

	private ValueTask Dispose()
	{
		disposeCount++;
		return ValueTask.CompletedTask;
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenDisposed_ThenTheContainerIsDisposedOnce()
	{
		disposeCount.Should().Be(1);
	}

	[Fact]
	public async Task WhenDisposedAgain_ThenTheContainerIsDisposedOnce()
	{
		await builtContainer.DisposeAsync();

		disposeCount.Should().Be(1);
	}

	[Fact]
	public void WhenResolved_ThenThrowsObjectDisposedException()
	{
		Action action = () => builtContainer.Resolve(typeof(object));
		action.Should().Throw<ObjectDisposedException>();
	}
}