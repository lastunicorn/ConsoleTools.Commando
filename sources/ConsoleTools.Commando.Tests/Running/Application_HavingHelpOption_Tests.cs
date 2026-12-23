using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using DustInTheWind.ConsoleTools.Commando.Tests.Routing;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Running;

[Collection(nameof(ProcessStateCollection))]
public class Application_HavingHelpOption_Tests : IAsyncLifetime
{
	private readonly StringWriter errorWriter = new();
	private TextWriter originalErrorWriter;
	private int exitCode;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;
		originalErrorWriter = Console.Error;
		Console.SetError(errorWriter);

		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(PriceCommand)));
		metadataContext.Commands.Add(new CommandMetadata(typeof(HelpCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		CommandExecutor commandExecutor = new(metadataContext, new CommandFactoryStub(), new ValueConverter(), cliSyntax);
		Application application = new(cliSyntax, commandResolver, commandExecutor, metadataContext) { Name = "app" };

		string[] args = { "price", "--help" };
		exitCode = await application.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Console.SetError(originalErrorWriter);
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenRun_ThenTheReturnedExitCodeIs0()
	{
		exitCode.Should().Be(0);
	}

	[Fact]
	public void WhenRun_ThenEnvironmentExitCodeIs0()
	{
		Environment.ExitCode.Should().Be(0);
	}

	[Fact]
	public void WhenRun_ThenTheMissingMandatoryParameterIsNotReported()
	{
		errorWriter.ToString().Should().BeEmpty();
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand
	{
		[NamedParameter("value")]
		public int Value { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	[HelpCommand("help")]
	private class HelpCommand : IConsoleCommand
	{
		[AnonymousParameter(Order = 1, IsMandatory = false)]
		public string CommandName { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}