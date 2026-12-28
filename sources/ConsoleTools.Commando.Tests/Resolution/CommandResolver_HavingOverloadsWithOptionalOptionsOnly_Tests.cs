using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// Of two commands with the same name and only optional options, the second with the option of the first and more,
/// neither marked as preferred, neither is the better match when both use every argument and both are partial
/// matches, as for the name alone, though the first leaves fewer options without a value. The first runs when it
/// gets a value for each of its parameters.
/// </summary>
public class CommandResolver_HavingOverloadsWithOptionalOptionsOnly_Tests
{
	[Fact]
	public void WhenResolved_ThenTheNameAloneThrowsMultipleCommandsMatchException()
	{
		Action action = () => Resolve("sessions");

		action.Should().Throw<MultipleCommandsMatchException>();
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

	[NamedCommand("sessions")]
	private class ListSessionsCommand : IConsoleCommand
	{
		[NamedParameter("date", IsMandatory = false)]
		public DateTime? Date { get; set; }

		[NamedParameter("sessions", IsMandatory = false)]
		public List<string> Sessions { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}