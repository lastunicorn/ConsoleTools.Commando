using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// A disabled help command does not run for an empty command line, as if it were not loaded.
/// </summary>
public class CommandResolver_HavingEmptyCommandLineWithDisabledHelpCommand_Tests
{
	private readonly Exception exception;

	public CommandResolver_HavingEmptyCommandLineWithDisabledHelpCommand_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(PriceCommand)));
		metadataContext.Commands.Add(new CommandMetadata(typeof(HelpCommand)));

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

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand
	{
		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	[HelpCommand("help", Enabled = false)]
	private class HelpCommand : IConsoleCommand
	{
		[AnonymousParameter(Order = 1, IsMandatory = false)]
		public string CommandName { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}