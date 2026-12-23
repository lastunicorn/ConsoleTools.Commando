using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Execution;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Execution;

/// <summary>
/// A value that cannot be converted to the type of its option is a usage error, which names the option as typed, and
/// the command is not executed.
/// </summary>
public class CommandExecutor_HavingInvalidValue_Tests : IAsyncLifetime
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

		string[] args = ["price", "--value", "abc"];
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
	public void WhenExecuted_ThenInvalidParameterValueExceptionIsThrown()
	{
		exception.Should().BeOfType<InvalidParameterValueException>();
	}

	[Fact]
	public void WhenExecuted_ThenTheExceptionHasTheCommandName()
	{
		exception.As<InvalidParameterValueException>().CommandName.Should().Be("price");
	}

	[Fact]
	public void WhenExecuted_ThenTheExceptionNamesTheOptionAsTyped()
	{
		exception.As<InvalidParameterValueException>().ParameterName.Should().Be("--value");
	}

	[Fact]
	public void WhenExecuted_ThenTheExceptionHasTheValue()
	{
		exception.As<InvalidParameterValueException>().Value.Should().Be("abc");
	}

	[Fact]
	public void WhenExecuted_ThenTheExceptionKeepsTheConversionError()
	{
		exception.InnerException.Should().NotBeNull();
	}

	[Fact]
	public void WhenExecuted_ThenTheCommandIsNotExecuted()
	{
		PriceCommand priceCommand = (PriceCommand)commandFactory.CreatedCommand;
		priceCommand.IsExecuted.Should().BeFalse();
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand
	{
		[NamedParameter("value")]
		public int Value { get; set; }

		public bool IsExecuted { get; private set; }

		public Task Execute()
		{
			IsExecuted = true;
			return Task.CompletedTask;
		}
	}
}