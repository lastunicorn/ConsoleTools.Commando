using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// With no help command to run, an empty command line is matched against the anonymous commands, as a command line
/// that starts with an option.
/// </summary>
public class CommandResolver_HavingEmptyCommandLineWithoutHelpCommand_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingEmptyCommandLineWithoutHelpCommand_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(PriceCommand)));
		metadataContext.Commands.Add(new CommandMetadata(typeof(DefaultCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = [];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheAnonymousCommandIsChosen()
	{
		commandBinding.Command.Type.Should().Be(typeof(DefaultCommand));
	}

	[Fact]
	public void WhenResolved_ThenNoParameterIsBound()
	{
		commandBinding.Values.Should().BeEmpty();
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand
	{
		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	[AnonymousCommand]
	private class DefaultCommand : IConsoleCommand
	{
		[NamedParameter("text", IsMandatory = false)]
		public string Text { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}