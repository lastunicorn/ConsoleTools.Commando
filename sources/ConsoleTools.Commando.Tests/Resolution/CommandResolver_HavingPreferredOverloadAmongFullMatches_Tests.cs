using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// Of two commands with the same name and the same optional option, the first marked as preferred, the first runs
/// when both are partial matches, as for the name alone. When both get a value for each of their parameters, the
/// preferred command is not the better match: only a tie between partial matches is broken by it.
/// </summary>
public class CommandResolver_HavingPreferredOverloadAmongFullMatches_Tests
{
	[Fact]
	public void WhenResolved_ThenTheNameAloneRunsThePreferredCommand()
	{
		CommandBinding commandBinding = Resolve("sessions");

		commandBinding.Command.Type.Should().Be(typeof(ListSessionDefinitionsCommand));
	}

	[Fact]
	public void WhenResolved_ThenTheOptionThrowsMultipleCommandsMatchException()
	{
		Action action = () => Resolve("sessions --sessions London");

		action.Should().Throw<MultipleCommandsMatchException>();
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

	[NamedCommand("sessions", IsPreferred = true)]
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
		[NamedParameter("sessions", IsMandatory = false)]
		public List<string> Sessions { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}