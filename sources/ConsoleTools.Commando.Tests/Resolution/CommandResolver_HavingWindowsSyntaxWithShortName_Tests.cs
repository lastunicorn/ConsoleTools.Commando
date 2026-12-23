using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// With the Windows syntax, "/v" is compared with the name, then with the short name.
/// </summary>
public class CommandResolver_HavingWindowsSyntaxWithShortName_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingWindowsSyntaxWithShortName_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(PriceCommand)));

		WindowsSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["price", "/v", "3"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheOptionIsBoundByItsShortName()
	{
		commandBinding.GetOptionValues("value").Should().Equal("3");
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