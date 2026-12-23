using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Execution;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Execution;

/// <summary>
/// A value that cannot be converted to the type of its operand is a usage error, which names the operand by its display
/// name.
/// </summary>
public class CommandExecutor_HavingInvalidOperandValue_Tests : IAsyncLifetime
{
	private readonly CommandFactoryStub commandFactory = new();
	private Exception exception;

	public async ValueTask InitializeAsync()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(HeadCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		TextWriterConsoleOutput consoleOutput = new(TextWriter.Null);
		CommandExecutor commandExecutor = new(metadataContext, commandFactory, new ValueConverter(), cliSyntax, consoleOutput);

		string[] args = ["head", "abc"];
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
	public void WhenExecuted_ThenTheExceptionNamesTheOperandByItsDisplayName()
	{
		exception.As<InvalidParameterValueException>().ParameterName.Should().Be("line count");
	}

	[NamedCommand("head")]
	private class HeadCommand : IConsoleCommand
	{
		[AnonymousParameter(Order = 1, DisplayName = "line count")]
		public int Count { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}