using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Routing;

/// <summary>
/// The Windows syntax compares the names without regard to case, and "/v" with the short name too.
/// </summary>
public class CommandRouter_HavingWindowsSyntax_Tests : IAsyncLifetime
{
	private readonly CommandFactoryStub commandFactory = new();
	private CommandCreatedEventArgs commandCreatedEventArgs;

	public async ValueTask InitializeAsync()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(PriceCommand)));

		WindowsSyntax cliSyntax = new();
		CommandRouter commandRouter = new(metadataContext, commandFactory, cliSyntax);
		commandRouter.CommandCreated += (_, e) => commandCreatedEventArgs = e;

		string[] args = ["PRICE", "/VALUE:3", "EUR"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		await commandRouter.Execute(commandLine);
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenExecuted_ThenTheCommandIsFoundWhateverTheCase()
	{
		commandFactory.CreatedCommand.Should().BeOfType<PriceCommand>();
	}

	[Fact]
	public void WhenExecuted_ThenTheOptionIsSet()
	{
		PriceCommand priceCommand = (PriceCommand)commandFactory.CreatedCommand;
		priceCommand.Value.Should().Be(3);
	}

	[Fact]
	public void WhenExecuted_ThenTheOperandIsSet()
	{
		PriceCommand priceCommand = (PriceCommand)commandFactory.CreatedCommand;
		priceCommand.Currency.Should().Be("EUR");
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