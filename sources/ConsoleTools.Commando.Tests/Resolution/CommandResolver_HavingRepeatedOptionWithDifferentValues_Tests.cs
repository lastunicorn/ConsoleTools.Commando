using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// An option that takes a single value cannot be given twice with different values.
/// </summary>
public class CommandResolver_HavingRepeatedOptionWithDifferentValues_Tests
{
	private readonly Exception exception;

	public CommandResolver_HavingRepeatedOptionWithDifferentValues_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(SessionsCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["sessions", "--date", "2026-01-15", "-d", "2026-01-16"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		try
		{
			commandResolver.Resolve(commandLine);
		}
		catch (Exception ex)
		{
			exception = ex;
		}
	}

	[Fact]
	public void WhenResolved_ThenOptionRepeatedExceptionIsThrown()
	{
		exception.Should().BeOfType<OptionRepeatedException>();
	}

	[Fact]
	public void WhenResolved_ThenTheExceptionNamesTheOptionAsTyped()
	{
		exception.As<OptionRepeatedException>().OptionName.Should().Be("--date");
	}

	[Fact]
	public void WhenResolved_ThenTheExceptionHasTheCommandName()
	{
		exception.As<OptionRepeatedException>().CommandName.Should().Be("sessions");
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