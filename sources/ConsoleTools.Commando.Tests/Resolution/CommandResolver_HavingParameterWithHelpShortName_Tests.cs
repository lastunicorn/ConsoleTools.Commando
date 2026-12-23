using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// A command that declares the short name of the help option keeps it for its own parameter.
/// </summary>
public class CommandResolver_HavingParameterWithHelpShortName_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingParameterWithHelpShortName_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(ConnectCommand)));
		metadataContext.Commands.Add(new CommandMetadata(typeof(HelpCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["connect", "-h", "db1"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheCommandIsChosen()
	{
		commandBinding.Command.Type.Should().Be(typeof(ConnectCommand));
	}

	[Fact]
	public void WhenResolved_ThenTheParameterTakesTheValue()
	{
		commandBinding.GetOptionValues("host").Should().Equal("db1");
	}

	[NamedCommand("connect")]
	private class ConnectCommand : IConsoleCommand
	{
		[NamedParameter("host", ShortName = 'h')]
		public string Host { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	[HelpCommand("help")]
	private class HelpCommand : IConsoleCommand
	{
		[AnonymousParameter(Order = 1, IsMandatory = false)]
		public string CommandName { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}