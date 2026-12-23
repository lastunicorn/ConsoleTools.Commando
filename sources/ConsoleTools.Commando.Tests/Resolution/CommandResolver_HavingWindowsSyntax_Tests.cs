using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// The Windows syntax compares the names without regard to case, and "/v" with the short name too.
/// </summary>
public class CommandResolver_HavingWindowsSyntax_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingWindowsSyntax_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(PriceCommand)));

		WindowsSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["PRICE", "/VALUE:3", "EUR"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheCommandIsFoundWhateverTheCase()
	{
		commandBinding.Command.Type.Should().Be(typeof(PriceCommand));
	}

	[Fact]
	public void WhenResolved_ThenTheCommandNameIsAsTyped()
	{
		commandBinding.CommandName.Should().Be("PRICE");
	}

	[Fact]
	public void WhenResolved_ThenTheOptionIsBound()
	{
		commandBinding.GetOptionValues("value").Should().Equal("3");
	}

	[Fact]
	public void WhenResolved_ThenTheOperandIsBound()
	{
		commandBinding.GetOperandValues(1).Should().Equal("EUR");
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