using System.Globalization;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Tests.Running;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

/// <summary>
/// The help of all the commands tells in which culture the values are read, when it is not the invariant one.
/// </summary>
[Collection(nameof(ProcessStateCollection))]
public class ApplicationBuilder_HavingParsingCultureAndHelpCommandRun_Tests : IAsyncLifetime
{
	private readonly StringWriter outputWriter = new();

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;

		ApplicationBuilderStub applicationBuilder = new ApplicationBuilderStub()
			.UseParsingCulture(new CultureInfo("ro-RO"))
			.UseConsoleOutput(new TextWriterConsoleOutput(outputWriter, TextWriter.Null));

		string[] args = ["help"];
		await applicationBuilder.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenRun_ThenTheHelpShowsTheParsingCulture()
	{
		outputWriter.ToString().Should().Contain("Parsing Culture: ro-RO");
	}
}