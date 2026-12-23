using DustInTheWind.ConsoleTools.Commando.Commands.Help;
using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Execution;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Execution;

/// <summary>
/// A usage error thrown by a command, like the help command asked about a command that does not exist, arrives as it
/// was thrown.
/// </summary>
public class CommandExecutor_HavingCommandThrowingUsageError_Tests : IAsyncLifetime
{
	private readonly CommandFactoryStub commandFactory = new();
	private Exception exception;

	public async ValueTask InitializeAsync()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(HelpCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		TextWriterConsoleOutput consoleOutput = new(TextWriter.Null);
		CommandExecutor commandExecutor = new(metadataContext, commandFactory, new ValueConverter(), cliSyntax, consoleOutput);

		string[] args = ["help", "nosuch"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);
		CommandBinding commandBinding = commandResolver.Resolve(commandLine);

		try
		{
			await commandExecutor.ExecuteAsync(commandBinding);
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
	public void WhenExecuted_ThenTheUsageErrorArrivesWithItsOwnType()
	{
		exception.Should().BeOfType<CommandNotFoundException>();
	}

	[Fact]
	public void WhenExecuted_ThenTheUsageErrorHasTheCommandName()
	{
		exception.As<CommandNotFoundException>().CommandName.Should().Be("nosuch");
	}

	[HelpCommand("help")]
	private class HelpCommand : IConsoleCommand<HelpViewModel>
	{
		[AnonymousParameter(Order = 1, IsMandatory = false)]
		public string CommandName { get; set; }

		public Task<HelpViewModel> Execute()
		{
			throw new CommandNotFoundException(CommandName);
		}
	}

	private class HelpViewModel
	{
	}
}