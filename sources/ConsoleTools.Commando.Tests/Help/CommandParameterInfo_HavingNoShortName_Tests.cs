using DustInTheWind.ConsoleTools.Commando.Commands.Help;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Help;

public class CommandParameterInfo_HavingNoShortName_Tests
{
	private readonly CommandParameterInfo commandParameterInfo;

	public CommandParameterInfo_HavingNoShortName_Tests()
	{
		CommandMetadata commandMetadata = new(typeof(PriceCommand));
		ParameterMetadata parameterMetadata = commandMetadata.EnumerateParameters()
			.Single(x => x.Name == "currency");

		commandParameterInfo = new CommandParameterInfo(parameterMetadata, new PosixSyntax());
	}

	[Fact]
	public void WhenCreated_ThenTheNameIsWrittenAsTyped()
	{
		commandParameterInfo.CommandLineName.Should().Be("--currency");
	}

	[Fact]
	public void WhenCreated_ThenTheShortNameIsNull()
	{
		commandParameterInfo.CommandLineShortName.Should().BeNull();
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