using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// Of two commands with the same name and only optional options, the first marked as preferred, the first runs when
/// both use every argument and both are partial matches, as for the name alone. The arguments still come first: the
/// second runs when the command line gives an option that only the second has.
/// </summary>
public class CommandResolver_HavingPreferredOverload_Tests
{
	[Theory]
	[InlineData("sessions")]
	[InlineData("sessions -s London")]
	[InlineData("sessions --sessions London")]
	public void WhenResolved_ThenACommandLineWithoutTheOptionsOfTheSecondCommandRunsThePreferredCommand(string commandLine)
	{
		CommandBinding commandBinding = Resolve(commandLine);

		commandBinding.Command.Type.Should().Be(typeof(ListSessionDefinitionsCommand));
	}

	[Theory]
	[InlineData("sessions --date 2025-03-10")]
	[InlineData("sessions --today")]
	[InlineData("sessions --timezone UTC")]
	[InlineData("sessions --date 2025-03-10 --sessions London")]
	public void WhenResolved_ThenACommandLineWithAnOptionOfTheSecondCommandRunsTheSecondCommand(string commandLine)
	{
		CommandBinding commandBinding = Resolve(commandLine);

		commandBinding.Command.Type.Should().Be(typeof(ListSessionsCommand));
	}

	private static CommandBinding Resolve(string commandLine)
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(ListSessionsCommand)));
		metadataContext.Commands.Add(new CommandMetadata(typeof(ListSessionDefinitionsCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = commandLine.Split(' ');
		TokenizedCommandLine tokenizedCommandLine = cliSyntax.Tokenize(args);

		return commandResolver.Resolve(tokenizedCommandLine);
	}

	[NamedCommand("sessions", IsPreferred = true)]
	private class ListSessionDefinitionsCommand : IConsoleCommand
	{
		[NamedParameter("sessions", ShortName = 's', IsMandatory = false)]
		public List<string> Sessions { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	[NamedCommand("sessions")]
	private class ListSessionsCommand : IConsoleCommand
	{
		[NamedParameter("date", ShortName = 'd', IsMandatory = false)]
		public DateTime? Date { get; set; }

		[NamedParameter("today", IsMandatory = false)]
		public bool Today { get; set; }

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