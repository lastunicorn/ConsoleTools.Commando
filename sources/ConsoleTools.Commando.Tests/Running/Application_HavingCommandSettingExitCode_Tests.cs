using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Tests.Routing;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Running;

[Collection(nameof(ProcessStateCollection))]
public class Application_HavingCommandSettingExitCode_Tests : IAsyncLifetime
{
	private int exitCode;

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;

		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(ListCommand)));

		PosixSyntax cliSyntax = new();
		CommandRouter commandRouter = new(metadataContext, new CommandFactoryStub(), cliSyntax);
		Application application = new(cliSyntax, commandRouter, metadataContext);

		string[] args = { "list" };
		exitCode = await application.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenRun_ThenTheReturnedExitCodeIsTheOneSetByTheCommand()
	{
		exitCode.Should().Be(4);
	}

	[Fact]
	public void WhenRun_ThenEnvironmentExitCodeIsTheOneSetByTheCommand()
	{
		Environment.ExitCode.Should().Be(4);
	}

	[NamedCommand("list")]
	private class ListCommand : IConsoleCommand
	{
		public Task Execute()
		{
			Environment.ExitCode = 4;
			return Task.CompletedTask;
		}
	}
}