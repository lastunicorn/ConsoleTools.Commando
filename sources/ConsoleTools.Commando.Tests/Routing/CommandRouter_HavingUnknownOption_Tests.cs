using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Routing;

/// <summary>
/// An unknown option takes the word after it, and both remain unused, instead of the word going to an operand.
/// </summary>
public class CommandRouter_HavingUnknownOption_Tests : IAsyncLifetime
{
	private readonly CommandFactoryStub commandFactory = new();
	private CommandCreatedEventArgs commandCreatedEventArgs;

	public async ValueTask InitializeAsync()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(PriceCommand)));

		PosixSyntax cliSyntax = new();
		CommandRouter commandRouter = new(metadataContext, commandFactory, cliSyntax);
		commandRouter.CommandCreated += (_, e) => commandCreatedEventArgs = e;

		string[] args = ["price", "--vlaue", "2", "--value", "3", "EUR", "USD"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		await commandRouter.Execute(commandLine);
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenExecuted_ThenTheKnownOptionIsSet()
	{
		PriceCommand priceCommand = (PriceCommand)commandFactory.CreatedCommand;
		priceCommand.Value.Should().Be(3);
	}

	[Fact]
	public void WhenExecuted_ThenTheWordAfterTheUnknownOptionIsNotAnOperand()
	{
		PriceCommand priceCommand = (PriceCommand)commandFactory.CreatedCommand;
		priceCommand.Currency.Should().Be("EUR");
	}

	[Fact]
	public void WhenExecuted_ThenTheUnusedArgumentsAreAsTypedInTheirOrder()
	{
		commandCreatedEventArgs.UnusedArguments.Should().Equal("--vlaue", "2", "USD");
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