using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// An unknown option close to the name of an option of the command, by a letter or two swapped, missing, added or
/// replaced, or by the case, suggests that option.
/// </summary>
public class CommandResolver_HavingMisspelledOption_Tests
{
	[Theory]
	[InlineData("--vlaue", "--value")]
	[InlineData("--sesions", "--sessions")]
	[InlineData("--sessionz", "--sessions")]
	[InlineData("--datee", "--date")]
	[InlineData("--Value", "--value")]
	[InlineData("--sesion", "--sessions")]
	public void WhenResolved_ThenTheClosestOptionIsSuggested(string unknownOption, string expectedSuggestion)
	{
		CommandBinding commandBinding = Resolve(["sessions", unknownOption]);

		commandBinding.Suggestion.Should().Be(expectedSuggestion);
	}

	private static CommandBinding Resolve(string[] args)
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(SessionsCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);
		return commandResolver.Resolve(commandLine);
	}

	[NamedCommand("sessions")]
	private class SessionsCommand : IConsoleCommand
	{
		[NamedParameter("date", ShortName = 'd', IsMandatory = false)]
		public string Date { get; set; }

		[NamedParameter("sessions", ShortName = 's', IsMandatory = false)]
		public List<string> Sessions { get; set; }

		[NamedParameter("value", IsMandatory = false)]
		public int Value { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}