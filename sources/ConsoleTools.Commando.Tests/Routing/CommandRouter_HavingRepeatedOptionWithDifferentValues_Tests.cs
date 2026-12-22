using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Routing;

/// <summary>
/// An option that takes a single value cannot be given twice with different values.
/// </summary>
public class CommandRouter_HavingRepeatedOptionWithDifferentValues_Tests : IAsyncLifetime
{
	private readonly CommandFactoryStub commandFactory = new();
	private Exception exception;

	public async ValueTask InitializeAsync()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(SessionsCommand)));

		PosixSyntax cliSyntax = new();
		CommandRouter commandRouter = new(metadataContext, commandFactory, cliSyntax);

		string[] args = ["sessions", "--date", "2026-01-15", "-d", "2026-01-16"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		try
		{
			await commandRouter.Execute(commandLine);
		}
		catch (Exception ex)
		{
			exception = ex;
		}
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenExecuted_ThenOptionRepeatedExceptionIsThrown()
	{
		exception.Should().BeOfType<OptionRepeatedException>();
	}

	[Fact]
	public void WhenExecuted_ThenTheExceptionNamesTheOptionAsTyped()
	{
		exception.As<OptionRepeatedException>().OptionName.Should().Be("--date");
	}

	[Fact]
	public void WhenExecuted_ThenTheExceptionHasTheCommandName()
	{
		exception.As<OptionRepeatedException>().CommandName.Should().Be("sessions");
	}

	[Fact]
	public void WhenExecuted_ThenTheCommandIsNotCreated()
	{
		commandFactory.CreatedCommand.Should().BeNull();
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