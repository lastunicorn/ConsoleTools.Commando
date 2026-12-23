using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// The suggestion is written the way the syntax writes the names.
/// </summary>
public class CommandResolver_HavingMisspelledOptionWithWindowsSyntax_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingMisspelledOptionWithWindowsSyntax_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(PriceCommand)));

		WindowsSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["price", "/vlaue:3"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheSuggestionIsWrittenWithTheWindowsSyntax()
	{
		commandBinding.Suggestion.Should().Be("/value");
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand
	{
		[NamedParameter("value", IsMandatory = false)]
		public int Value { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}