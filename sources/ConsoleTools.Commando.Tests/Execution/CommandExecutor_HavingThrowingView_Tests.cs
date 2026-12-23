using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Execution;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Execution;

/// <summary>
/// An exception thrown by the view of a view model arrives as it was thrown: no longer wrapped in a
/// TargetInvocationException, then in an exception whose message starts with "Command execution error.".
/// </summary>
public class CommandExecutor_HavingThrowingView_Tests : IAsyncLifetime
{
	private readonly CommandFactoryStub commandFactory = new();
	private Exception exception;

	public async ValueTask InitializeAsync()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(PriceCommand)));
		metadataContext.Views.Add(new ViewMetadata(typeof(PriceView)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		TextWriterConsoleOutput consoleOutput = new(TextWriter.Null);
		CommandExecutor commandExecutor = new(metadataContext, commandFactory, new ValueConverter(), cliSyntax, consoleOutput);

		string[] args = ["price"];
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
		exception.Should().BeOfType<InvalidOperationException>();
	}

	[Fact]
	public void WhenExecuted_ThenTheExceptionHasItsOwnMessage()
	{
		exception.Message.Should().Be("thrown by the view");
	}

	[Fact]
	public void WhenExecuted_ThenTheStackTraceStartsWhereTheExceptionWasThrown()
	{
		exception.StackTrace.Should().Contain("PriceView.Display");
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand<PriceViewModel>
	{
		public Task<PriceViewModel> Execute()
		{
			return Task.FromResult(new PriceViewModel());
		}
	}

	private class PriceViewModel
	{
	}

	private class PriceView : IView<PriceViewModel>
	{
		public void Display(PriceViewModel viewModel)
		{
			throw new InvalidOperationException("thrown by the view");
		}
	}
}