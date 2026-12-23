using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// An unknown option that is not close to any name of the command suggests nothing: more than two edits, edits on
/// half of the name or more, or a short option, which has a single letter.
/// </summary>
public class CommandResolver_HavingUnknownOptionFarFromTheNames_Tests
{
	[Theory]
	[InlineData("--color")]
	[InlineData("--val")]
	[InlineData("--dt")]
	[InlineData("-x")]
	[InlineData("-vx")]
	public void WhenResolved_ThenNothingIsSuggested(string unknownOption)
	{
		CommandBinding commandBinding = Resolve(["price", unknownOption]);

		commandBinding.Suggestion.Should().BeNull();
	}

	[Fact]
	public void WhenResolvedWithoutUnknownOption_ThenNothingIsSuggested()
	{
		CommandBinding commandBinding = Resolve(["price", "--value", "3"]);

		commandBinding.Suggestion.Should().BeNull();
	}

	private static CommandBinding Resolve(string[] args)
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(PriceCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);
		return commandResolver.Resolve(commandLine);
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand
	{
		[NamedParameter("value", ShortName = 'v', IsMandatory = false)]
		public int Value { get; set; }

		[NamedParameter("date", IsMandatory = false)]
		public string Date { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}