using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Routing;

/// <summary>
/// "--" ends the options, including one that waits for its value.
/// </summary>
public class CommandRouter_HavingOptionValueAfterEndOfOptions_Tests : IAsyncLifetime
{
	private readonly CommandFactoryStub commandFactory = new();
	private Exception exception;

	public async ValueTask InitializeAsync()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(TextCommand)));

		PosixSyntax cliSyntax = new();
		CommandRouter commandRouter = new(metadataContext, commandFactory, cliSyntax);

		string[] args = ["text", "--value", "--", "hello"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		try
		{
			await commandRouter.Execute(commandLine);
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
	public void WhenExecuted_ThenOptionValueMissingExceptionIsThrown()
	{
		exception.Should().BeOfType<OptionValueMissingException>();
	}

	[Fact]
	public void WhenExecuted_ThenTheExceptionNamesTheOptionAsTyped()
	{
		exception.As<OptionValueMissingException>().OptionName.Should().Be("--value");
	}

	[Fact]
	public void WhenExecuted_ThenTheExceptionHasTheCommandName()
	{
		exception.As<OptionValueMissingException>().CommandName.Should().Be("text");
	}

	[Fact]
	public void WhenExecuted_ThenTheCommandIsNotCreated()
	{
		commandFactory.CreatedCommand.Should().BeNull();
	}

	[NamedCommand("text")]
	private class TextCommand : IConsoleCommand
	{
		[NamedParameter("value", ShortName = 'v')]
		public string Value { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}