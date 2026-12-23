using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// An option that takes a single value can be given twice with the same value.
/// </summary>
public class CommandResolver_HavingRepeatedOptionWithSameValue_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingRepeatedOptionWithSameValue_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(SessionsCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["sessions", "--date", "2026-01-15", "-d", "2026-01-15"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheOptionIsBound()
	{
		commandBinding.GetOptionValues("date").Should().Equal("2026-01-15");
	}

	[NamedCommand("sessions")]
	private class SessionsCommand : IConsoleCommand
	{
		[NamedParameter("date", ShortName = 'd')]
		public string Date { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}