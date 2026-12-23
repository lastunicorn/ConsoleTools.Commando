using DustInTheWind.ConsoleTools.Commando.Commands.Help;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Help;

public class CommandParameterInfo_HavingValueName_Tests
{
	private readonly CommandParameterInfo commandParameterInfo;

	public CommandParameterInfo_HavingValueName_Tests()
	{
		CommandMetadata commandMetadata = new(typeof(SessionsCommand));
		ParameterMetadata parameterMetadata = commandMetadata.EnumerateParameters()
			.Single(x => x.Name == "date");

		commandParameterInfo = new CommandParameterInfo(parameterMetadata, new PosixSyntax());
	}

	[Fact]
	public void WhenCreated_ThenTheValueNameIsTheOneOfTheAttribute()
	{
		commandParameterInfo.ValueName.Should().Be("yyyy-MM-dd");
	}

	[NamedCommand("sessions")]
	private class SessionsCommand : IConsoleCommand
	{
		[NamedParameter("date", ValueName = "yyyy-MM-dd")]
		public DateOnly Date { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}