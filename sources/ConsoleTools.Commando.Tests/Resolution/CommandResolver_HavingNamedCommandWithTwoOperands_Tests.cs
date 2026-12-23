using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

public class CommandResolver_HavingNamedCommandWithTwoOperands_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingNamedCommandWithTwoOperands_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(CopyCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = { "copy", "source.txt", "destination.txt" };
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheFirstOperandIsBound()
	{
		commandBinding.GetOperandValues(1).Should().Equal("source.txt");
	}

	[Fact]
	public void WhenResolved_ThenTheSecondOperandIsBound()
	{
		commandBinding.GetOperandValues(2).Should().Equal("destination.txt");
	}

	[Fact]
	public void WhenResolved_ThenNoArgumentIsUnknown()
	{
		commandBinding.UnknownArguments.Should().BeEmpty();
	}

	[NamedCommand("copy")]
	private class CopyCommand : IConsoleCommand
	{
		[AnonymousParameter(Order = 1)]
		public string Source { get; set; }

		[AnonymousParameter(Order = 2)]
		public string Destination { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}