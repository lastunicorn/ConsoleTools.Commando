using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// Of two commands with the same name and only optional options, the second with the option of the first and more,
/// and marked as preferred, the second runs when both are partial matches, as for the name alone. The first still
/// runs when it gets a value for each of its parameters, since a full match is better than a partial one, preferred or
/// not.
/// </summary>
public class CommandResolver_HavingPreferredOverloadWithMoreOptions_Tests
{
	[Fact]
	public void WhenResolved_ThenTheNameAloneRunsThePreferredCommand()
	{
		CommandBinding commandBinding = Resolve("sessions");

		commandBinding.Command.Type.Should().Be(typeof(ListSessionsCommand));
	}

	[Fact]
	public void WhenResolved_ThenTheOptionOfTheFirstCommandRunsTheFirstCommand()
	{
		CommandBinding commandBinding = Resolve("sessions --sessions London");

		commandBinding.Command.Type.Should().Be(typeof(ListSessionDefinitionsCommand));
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
		[NamedParameter("sessions", IsMandatory = false)]
		public List<string> Sessions { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	[NamedCommand("sessions", IsPreferred = true)]
	private class ListSessionsCommand : IConsoleCommand
	{
		[NamedParameter("date", IsMandatory = false)]
		public DateTime? Date { get; set; }

		[NamedParameter("sessions", IsMandatory = false)]
		public List<string> Sessions { get; set; }

		[NamedParameter("timezone", IsMandatory = false)]
		public string Timezone { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}