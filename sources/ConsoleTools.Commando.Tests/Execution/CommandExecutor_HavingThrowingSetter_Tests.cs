using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Execution;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Execution;

/// <summary>
/// An exception thrown by the setter of a parameter arrives as it was thrown, not wrapped in a
/// TargetInvocationException.
/// </summary>
public class CommandExecutor_HavingThrowingSetter_Tests : IAsyncLifetime
{
	private readonly CommandFactoryStub commandFactory = new();
	private Exception exception;

	public async ValueTask InitializeAsync()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(PriceCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		TextWriterConsoleOutput consoleOutput = new(TextWriter.Null);
		CommandExecutor commandExecutor = new(metadataContext, commandFactory, new ValueConverter(), cliSyntax, consoleOutput);

		string[] args = ["price", "--value", "-1"];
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
		exception.Should().BeOfType<ArgumentOutOfRangeException>();
	}

	[Fact]
	public void WhenExecuted_ThenTheExceptionHasItsOwnMessage()
	{
		exception.Message.Should().Be("The price cannot be negative. (Parameter 'value')");
	}

	[Fact]
	public void WhenExecuted_ThenTheStackTraceStartsWhereTheExceptionWasThrown()
	{
		exception.StackTrace.Should().Contain("PriceCommand.set_Value");
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand
	{
		private int amount;

		[NamedParameter("value")]
		public int Value
		{
			get => amount;
			set => amount = value >= 0
				? value
				: throw new ArgumentOutOfRangeException(nameof(value), "The price cannot be negative.");
		}

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}