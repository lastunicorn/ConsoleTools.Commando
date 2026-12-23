using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// An unknown option takes the word after it, and both are unknown arguments, instead of the word going to an operand.
/// </summary>
public class CommandResolver_HavingUnknownOption_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingUnknownOption_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(PriceCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["price", "--vlaue", "2", "--value", "3", "EUR", "USD"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheKnownOptionIsBound()
	{
		commandBinding.GetOptionValues("value").Should().Equal("3");
	}

	[Fact]
	public void WhenResolved_ThenTheWordAfterTheUnknownOptionIsNotAnOperand()
	{
		commandBinding.GetOperandValues(1).Should().Equal("EUR");
	}

	[Fact]
	public void WhenResolved_ThenTheUnknownArgumentsAreAsTypedInTheirOrder()
	{
		commandBinding.UnknownArguments.Should().Equal("--vlaue", "2", "USD");
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand
	{
		[NamedParameter("value", ShortName = 'v')]
		public int Value { get; set; }

		[AnonymousParameter(Order = 1, IsMandatory = false)]
		public string Currency { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}