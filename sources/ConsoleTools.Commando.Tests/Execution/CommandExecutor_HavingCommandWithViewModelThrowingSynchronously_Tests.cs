using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Execution;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Execution;

/// <summary>
/// An exception thrown by a command with a view model, before it returns its task, arrives as it was thrown: no longer
/// wrapped in a TargetInvocationException, then in an exception whose message starts with "Command execution error.".
/// </summary>
public class CommandExecutor_HavingCommandWithViewModelThrowingSynchronously_Tests : IAsyncLifetime
{
	private readonly CommandFactoryStub commandFactory = new();
	private Exception exception;

	public async ValueTask InitializeAsync()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(FailCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		TextWriterConsoleOutput consoleOutput = new(TextWriter.Null);
		CommandExecutor commandExecutor = new(metadataContext, commandFactory, new ValueConverter(), cliSyntax, consoleOutput);

		string[] args = ["fail"];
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
	public void WhenExecuted_ThenTheExceptionHasItsOwnType()
	{
		exception.Should().BeOfType<InvalidDataException>();
	}

	[Fact]
	public void WhenExecuted_ThenTheExceptionHasItsOwnMessage()
	{
		exception.Message.Should().Be("thrown by the command");
	}

	[Fact]
	public void WhenExecuted_ThenTheStackTraceStartsWhereTheExceptionWasThrown()
	{
		exception.StackTrace.Should().Contain("FailCommand.Execute");
	}

	[NamedCommand("fail")]
	private class FailCommand : IConsoleCommand<FailViewModel>
	{
		public Task<FailViewModel> Execute()
		{
			throw new InvalidDataException("thrown by the command");
		}
	}

	private class FailViewModel
	{
	}
}