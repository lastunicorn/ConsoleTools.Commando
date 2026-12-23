using DustInTheWind.ConsoleTools.Commando.Setup;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

/// <summary>
/// A container that is disposed synchronously, like a Ninject kernel.
/// </summary>
public class BuiltContainer_HavingSynchronousDisposal_Tests : IAsyncLifetime
{
	private int disposeCount;

	public async ValueTask InitializeAsync()
	{
		BuiltContainer builtContainer = new(_ => new object(), Dispose);
		await builtContainer.DisposeAsync();
	}

	private void Dispose()
	{
		disposeCount++;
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
}