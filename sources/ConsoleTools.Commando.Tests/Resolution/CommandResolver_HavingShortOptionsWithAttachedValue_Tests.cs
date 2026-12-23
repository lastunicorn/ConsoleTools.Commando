using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// In a group of short options, the flags come first, and the first letter that takes a value takes the rest.
/// </summary>
public class CommandResolver_HavingShortOptionsWithAttachedValue_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingShortOptionsWithAttachedValue_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(HeadCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["head", "-fn5"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheFlagIsGivenWithoutValue()
	{
		commandBinding.GetOptionValues("follow").Should().ContainSingle().Which.Should().BeNull();
	}

	[Fact]
	public void WhenResolved_ThenTheOptionTakesTheRestOfTheGroup()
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