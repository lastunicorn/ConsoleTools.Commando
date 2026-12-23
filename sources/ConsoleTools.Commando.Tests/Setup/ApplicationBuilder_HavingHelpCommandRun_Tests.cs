using DustInTheWind.ConsoleTools.Commando.Tests.Running;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

/// <summary>
/// The built-in help command and its view are created through the container, with their dependencies.
/// </summary>
[Collection(nameof(ProcessStateCollection))]
public class ApplicationBuilder_HavingHelpCommandRun_Tests : IAsyncLifetime
{
	private readonly StringWriter outputWriter = new();
	private TextWriter originalOutputWriter;
	private int exitCode;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;
		originalOutputWriter = Console.Out;
		Console.SetOut(outputWriter);

		ApplicationBuilderStub applicationBuilder = new();

		string[] args = { "help" };
		exitCode = await applicationBuilder.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Console.SetOut(originalOutputWriter);
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenRun_ThenTheReturnedExitCodeIs0()
	{
		exitCode.Should().Be(0);
	}

	[Fact]
	public void WhenRun_ThenTheHelpListsTheHelpCommand()
	{
		outputWriter.ToString().Should().Contain("Display more details about the available commands.");
	}

	[Fact]
	public void WhenRun_ThenTheInvariantParsingCultureIsNotMentioned()
	{
		outputWriter.ToString().Should().NotContain("Culture");
	}
}