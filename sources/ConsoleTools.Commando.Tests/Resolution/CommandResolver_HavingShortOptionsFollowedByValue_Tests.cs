using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// The last letter of a group of short options takes the next token when it needs a value.
/// </summary>
public class CommandResolver_HavingShortOptionsFollowedByValue_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingShortOptionsFollowedByValue_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(HeadCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["head", "-fn", "5"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheFlagIsGivenWithoutValue()
	{
		commandBinding.GetOptionValues("follow").Should().ContainSingle().Which.Should().BeNull();
	}

	[Fact]
	public void WhenResolved_ThenTheLastLetterTakesTheNextToken()
	{
		commandBinding.GetOptionValues("lines").Should().Equal("5");
	}

	[NamedCommand("head")]
	private class HeadCommand : IConsoleCommand
	{
		[NamedParameter("follow", ShortName = 'f', IsMandatory = false)]
		public bool Follow { get; set; }

		[NamedParameter("lines", ShortName = 'n', IsMandatory = false)]
		public int Lines { get; set; }

		[NamedParameter("define", ShortName = 'D', IsMandatory = false)]
		public string Definition { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}