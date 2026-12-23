using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

/// <summary>
/// A builder disposed before it built the application has no container to dispose, and builds nothing more.
/// </summary>
public class ApplicationBuilder_HavingBeenDisposedBeforeBuilt_Tests : IAsyncLifetime
{
	private readonly ApplicationBuilderStub applicationBuilder = new();
	private Exception exception;

	public async ValueTask InitializeAsync()
	{
		await applicationBuilder.DisposeAsync();

		try
		{
			applicationBuilder.Build();
		}
		catch (Exception ex)
		{
			exception = ex;
		}
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenBuilt_ThenThrowsObjectDisposedException()
	{
		exception.Should().BeOfType<ObjectDisposedException>();
	}

	[Fact]
	public void WhenBuilt_ThenNoContainerIsBuilt()
	{
		applicationBuilder.Container.Should().BeNull();
	}
}