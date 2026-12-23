using DustInTheWind.ConsoleTools.Commando.Commands.Help;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Help;

public class CommandParameterInfo_HavingDefaultValueText_Tests
{
	private readonly CommandParameterInfo commandParameterInfo;

	public CommandParameterInfo_HavingDefaultValueText_Tests()
	{
		CommandMetadata commandMetadata = new(typeof(SessionsCommand));
		ParameterMetadata parameterMetadata = commandMetadata.EnumerateParameters()
			.Single(x => x.Name == "sessions");

		commandParameterInfo = new CommandParameterInfo(parameterMetadata, new PosixSyntax());
	}

	[Fact]
	public void WhenCreated_ThenTheDefaultValueTextIsTheOneOfTheAttribute()
	{
		commandParameterInfo.DefaultValueText.Should().Be("all sessions");
	}

	[NamedCommand("sessions")]
	private class SessionsCommand : IConsoleCommand
	{
		[NamedParameter("sessions", IsMandatory = false, DefaultValueText = "all sessions")]
		public string[] Sessions { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}