using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

/// <summary>
/// An application built with <c>Build</c>, and run by the caller, whose container is disposed by disposing the
/// builder.
/// </summary>
public class ApplicationBuilder_HavingBeenBuiltAndDisposed_Tests : IAsyncLifetime
{
	private readonly ApplicationBuilderStub applicationBuilder = new();

	public async ValueTask InitializeAsync()
	{
		applicationBuilder.Build();
		await applicationBuilder.DisposeAsync();
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenDisposed_ThenTheContainerIsDisposedOnce()
	{
		applicationBuilder.Container.DisposeCount.Should().Be(1);
	}

	[Fact]
	public async Task WhenDisposedAgain_ThenTheContainerIsDisposedOnce()
	{
		await applicationBuilder.DisposeAsync();

		applicationBuilder.Container.DisposeCount.Should().Be(1);
	}
}