using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// "--" ends the options, including one that waits for its value.
/// </summary>
public class CommandResolver_HavingOptionValueAfterEndOfOptions_Tests
{
	private readonly Exception exception;

	public CommandResolver_HavingOptionValueAfterEndOfOptions_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(TextCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["text", "--value", "--", "hello"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		try
		{
			commandResolver.Resolve(commandLine);
		}
		catch (Exception ex)
		{
			exception = ex;
		}
	}

	[Fact]
	public void WhenResolved_ThenOptionValueMissingExceptionIsThrown()
	{
		exception.Should().BeOfType<OptionValueMissingException>();
	}

	[Fact]
	public void WhenResolved_ThenTheExceptionNamesTheOptionAsTyped()
	{
		exception.As<OptionValueMissingException>().OptionName.Should().Be("--value");
	}

	[Fact]
	public void WhenResolved_ThenTheExceptionHasTheCommandName()
	{
		exception.As<OptionValueMissingException>().CommandName.Should().Be("text");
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