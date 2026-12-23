using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Routing;

public class CommandResolver_HavingNamedCommandWithOperand_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingNamedCommandWithOperand_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(ReadCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = { "read", "file.txt" };
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheNamedCommandIsChosen()
	{
		commandBinding.Command.Type.Should().Be(typeof(ReadCommand));
	}

	[Fact]
	public void WhenResolved_ThenTheFirstOperandIsTheArgumentAfterTheName()
	{
		commandBinding.GetOperandValues(1).Should().Equal("file.txt");
	}

	[Fact]
	public void WhenResolved_ThenNoArgumentRemainsUnused()
	{
		commandBinding.UnusedArguments.Should().BeEmpty();
	}

	[NamedCommand("read")]
	private class ReadCommand : IConsoleCommand
	{
		[AnonymousParameter(Order = 1)]
		public string FilePath { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}