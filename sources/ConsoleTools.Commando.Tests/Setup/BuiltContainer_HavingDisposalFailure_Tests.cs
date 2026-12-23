using DustInTheWind.ConsoleTools.Commando.Setup;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

/// <summary>
/// A container whose disposal fails is not disposed again.
/// </summary>
public class BuiltContainer_HavingDisposalFailure_Tests : IAsyncLifetime
{
	private readonly InvalidOperationException disposeException = new("A file could not be flushed.");
	private BuiltContainer builtContainer;
	private int disposeCount;
	private Exception exception;

	public async ValueTask InitializeAsync()
	{
		builtContainer = new BuiltContainer(_ => new object(), Dispose);

		try
		{
			await builtContainer.DisposeAsync();
		}
		catch (Exception ex)
		{
			exception = ex;
		}
	}

	private ValueTask Dispose()
	{
		disposeCount++;
		return ValueTask.FromException(disposeException);
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenDisposed_ThenTheExceptionOfTheContainerIsThrown()
	{
		exception.Should().BeSameAs(disposeException);
	}

	[Fact]
	public async Task WhenDisposedAgain_ThenTheContainerIsNotDisposedAgain()
	{
		await builtContainer.DisposeAsync();

		disposeCount.Should().Be(1);
	}
}