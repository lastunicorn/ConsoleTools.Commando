using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// An empty command line, with no help command and no anonymous command, is an unknown command.
/// </summary>
public class CommandResolver_HavingEmptyCommandLineWithoutAnyCommandToRun_Tests
{
	private readonly Exception exception;

	public CommandResolver_HavingEmptyCommandLineWithoutAnyCommandToRun_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(PriceCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = [];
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
	public void WhenResolved_ThenUnknownCommandExceptionIsThrown()
	{
		exception.Should().BeOfType<UnknownCommandException>();
	}

	[Fact]
	public void WhenResolved_ThenTheExceptionHasNoCommandName()
	{
		exception.As<UnknownCommandException>().CommandName.Should().BeNull();
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand
	{
		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}