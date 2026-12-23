using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// With no help command, an empty command line does not give the mandatory parameters of the anonymous command.
/// </summary>
public class CommandResolver_HavingEmptyCommandLineAndAnonymousCommandWithMandatoryParameter_Tests
{
	private readonly Exception exception;

	public CommandResolver_HavingEmptyCommandLineAndAnonymousCommandWithMandatoryParameter_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(DefaultCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = [];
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
	public void WhenResolved_ThenParameterMissingExceptionIsThrown()
	{
		exception.Should().BeOfType<ParameterMissingException>();
	}

	[Fact]
	public void WhenResolved_ThenTheExceptionNamesTheMissingParameterAsTyped()
	{
		exception.As<ParameterMissingException>().ParameterNames.Should().Equal("--text");
	}

	[AnonymousCommand]
	private class DefaultCommand : IConsoleCommand
	{
		[NamedParameter("text")]
		public string Text { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}