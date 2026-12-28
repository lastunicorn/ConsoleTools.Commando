using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// A command without parameters gets a value for each of its parameters whatever the command line, but uses none of
/// its arguments. So a command of the same name that uses them all runs instead, even when some of its optional
/// parameters get no value. The command without parameters runs for the name alone.
/// </summary>
public class CommandResolver_HavingOverloadWithoutParameters_Tests
{
	[Fact]
	public void WhenResolved_ThenTheNameAloneRunsTheCommandWithoutParameters()
	{
		CommandBinding commandBinding = Resolve("sessions");

		commandBinding.Command.Type.Should().Be(typeof(ListSessionDefinitionsCommand));
	}

	[Theory]
	[InlineData("sessions --date 2025-03-10")]
	[InlineData("sessions --date 2025-03-10 -s London")]
	[InlineData("sessions --date 2025-03-10 -s London -t UTC+2")]
	public void WhenResolved_ThenACommandLineWithTheMandatoryOptionRunsTheCommandWithParameters(string commandLine)
	{
		CommandBinding commandBinding = Resolve(commandLine);

		commandBinding.Command.Type.Should().Be(typeof(ListSessionsCommand));
	}

	private static CommandBinding Resolve(string commandLine)
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(ListSessionDefinitionsCommand)));
		metadataContext.Commands.Add(new CommandMetadata(typeof(ListSessionsCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = commandLine.Split(' ');
		TokenizedCommandLine tokenizedCommandLine = cliSyntax.Tokenize(args);

		return commandResolver.Resolve(tokenizedCommandLine);
	}

	[NamedCommand("sessions")]
	private class ListSessionDefinitionsCommand : IConsoleCommand
	{
		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	[NamedCommand("sessions")]
	private class ListSessionsCommand : IConsoleCommand
	{
		[NamedParameter("date", ShortName = 'd')]
		public string Date { get; set; }

		[NamedParameter("sessions", ShortName = 's', IsMandatory = false)]
		public List<string> Sessions { get; set; }

		[NamedParameter("timezone", ShortName = 't', IsMandatory = false)]
		public string Timezone { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}