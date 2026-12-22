using DustInTheWind.ConsoleTools.Commando.Commands.Help;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Help;

public class CommandParameterInfo_HavingWindowsSyntax_Tests
{
	private readonly CommandParameterInfo commandParameterInfo;

	public CommandParameterInfo_HavingWindowsSyntax_Tests()
	{
		CommandMetadata commandMetadata = new(typeof(PriceCommand));
		ParameterMetadata parameterMetadata = commandMetadata.EnumerateParameters()
			.Single(x => x.Name == "value");

		commandParameterInfo = new CommandParameterInfo(parameterMetadata, new WindowsSyntax());
	}

	[Fact]
	public void WhenCreated_ThenTheNameIsWrittenAsTyped()
	{
		commandParameterInfo.CommandLineName.Should().Be("/value");
	}

	[Fact]
	public void WhenCreated_ThenTheShortNameIsWrittenAsTyped()
	{
		commandParameterInfo.CommandLineShortName.Should().Be("/v");
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand
	{
		[NamedParameter("value", ShortName = 'v')]
		public int Value { get; set; }

		[NamedParameter("currency")]
		public string Currency { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}