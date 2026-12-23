using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// A flag given several times is set once.
/// </summary>
public class CommandResolver_HavingRepeatedFlag_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingRepeatedFlag_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(ListCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["list", "-vvv"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheFlagIsGivenOnceWithoutValue()
	{
		commandBinding.GetOptionValues("verbose").Should().ContainSingle().Which.Should().BeNull();
	}

	[Fact]
	public void WhenResolved_ThenNoArgumentIsUnknown()
	{
		commandBinding.UnknownArguments.Should().BeEmpty();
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