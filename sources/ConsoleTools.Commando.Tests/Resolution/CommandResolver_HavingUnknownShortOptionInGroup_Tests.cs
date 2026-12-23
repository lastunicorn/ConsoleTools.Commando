using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// An unknown letter in a group of short options is an unknown argument, written alone.
/// </summary>
public class CommandResolver_HavingUnknownShortOptionInGroup_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingUnknownShortOptionInGroup_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(ListCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["list", "-vx"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheKnownFlagIsGivenWithoutValue()
	{
		commandBinding.GetOptionValues("verbose").Should().ContainSingle().Which.Should().BeNull();
	}

	[Fact]
	public void WhenResolved_ThenTheLetterIsAnUnknownArgument()
	{
		commandBinding.UnknownArguments.Should().Equal("-x");
	}

	[NamedCommand("list")]
	private class ListCommand : IConsoleCommand
	{
		[NamedParameter("verbose", ShortName = 'v', IsMandatory = false)]
		public bool Verbose { get; set; }

		[NamedParameter("name", ShortName = 'n', IsMandatory = false)]
		public List<string> Names { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}