namespace DustInTheWind.ConsoleTools.Commando.Setup;

/// <summary>
/// A dependency injection container built by a setup package, as returned by
/// <see cref="ApplicationBuilderBase{TBuilder}.BuildContainer"/>: a function that resolves a service from it, and one
/// that disposes it. Commando resolves the <see cref="Application"/> through it, and disposes it when the run ends.
/// </summary>
/// <param name="resolve">
/// Resolves a service from the container, or throws when the container cannot provide it.
/// </param>
/// <param name="disposeAsync">
/// Disposes the container, and with it the services that it created and keeps, like the disposable singletons.
/// </param>
public sealed class BuiltContainer(Func<Type, object> resolve, Func<ValueTask> disposeAsync) : IAsyncDisposable
{
	private readonly Func<Type, object> resolve = resolve ?? throw new ArgumentNullException(nameof(resolve));
	private readonly Func<ValueTask> disposeAsync = disposeAsync ?? throw new ArgumentNullException(nameof(disposeAsync));
	private bool isDisposed;

	/// <summary>
	/// Initializes a new instance of the <see cref="BuiltContainer"/> class, for a container that is disposed
	/// synchronously, like a Ninject kernel: <c>new BuiltContainer(x => kernel.Get(x), kernel.Dispose)</c>.
	/// </summary>
	/// <param name="resolve">
	/// Resolves a service from the container, or throws when the container cannot provide it.
	/// </param>
	/// <param name="dispose">
	/// Disposes the container, and with it the services that it created and keeps, like the disposable singletons.
	/// </param>
	public BuiltContainer(Func<Type, object> resolve, Action dispose)
		: this(resolve, ToDisposeAsync(dispose))
	{
	}

	private static Func<ValueTask> ToDisposeAsync(Action dispose)
	{
		if (dispose == null)
			throw new ArgumentNullException(nameof(dispose));

		return () =>
		{
			dispose();
			return ValueTask.CompletedTask;
		};
	}

	/// <summary>
	/// Resolves a service from the container.
	/// </summary>
	/// <param name="serviceType">The type by which the service is registered.</param>
	/// <returns>The service, as created or kept by the container.</returns>
	/// <exception cref="ObjectDisposedException">The container is disposed.</exception>
	public object Resolve(Type serviceType)
	{
		if (serviceType == null)
			throw new ArgumentNullException(nameof(serviceType));

		ObjectDisposedException.ThrowIf(isDisposed, this);

		return resolve(serviceType);
	}

	/// <summary>
	/// Disposes the container, and with it the services that it created and keeps. Only the first call disposes it,
	/// even when it fails: the later calls do nothing.
	/// </summary>
	public async ValueTask DisposeAsync()
	{
		if (isDisposed)
			return;

		isDisposed = true;
		await disposeAsync();
	}
}