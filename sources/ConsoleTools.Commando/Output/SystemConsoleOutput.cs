namespace DustInTheWind.ConsoleTools.Commando.Output;

/// <summary>
/// The console of the process, the default output: <see cref="Console.Out"/> and <see cref="Console.Error"/>, in the
/// colors given. The streams are read at each write, so that <see cref="Console.SetOut"/> and
/// <see cref="Console.SetError"/> still redirect what Commando writes.
/// </summary>
public class SystemConsoleOutput : IConsoleOutput
{
	/// <summary>
	/// Writes to <see cref="Console.Out"/>.
	/// </summary>
	public IConsoleWriter Out { get; } = new SystemConsoleWriter(() => Console.Out);

	/// <summary>
	/// Writes to <see cref="Console.Error"/>.
	/// </summary>
	public IConsoleWriter Error { get; } = new SystemConsoleWriter(() => Console.Error);
}