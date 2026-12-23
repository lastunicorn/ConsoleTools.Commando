using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// A collection option of any type, like an array, can be given several times, and gets the values of all of them.
/// </summary>
public class CommandResolver_HavingRepeatedArrayOption_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingRepeatedArrayOption_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(ListCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["list", "-n", "a", "--name", "b,c"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheArrayHasTheValuesOfAllTheOccurrences()
	{
		commandBinding.GetOptionValues("name").Should().Equal("a", "b,c");
	}

	[NamedCommand("list")]
	private class ListCommand : IConsoleCommand
	{
		[NamedParameter("name", ShortName = 'n')]
		public string[] Names { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}