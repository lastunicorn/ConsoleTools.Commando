using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// "--v" is the name "v", not the short name 'v'.
/// </summary>
public class CommandResolver_HavingShortNameWrittenAsLongName_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingShortNameWrittenAsLongName_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(ListCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["list", "--v"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheFlagIsNotGiven()
	{
		commandBinding.GetOptionValues("verbose").Should().BeNull();
	}

	[Fact]
	public void WhenResolved_ThenTheOptionIsAnUnknownArgument()
	{
		commandBinding.UnknownArguments.Should().Equal("--v");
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