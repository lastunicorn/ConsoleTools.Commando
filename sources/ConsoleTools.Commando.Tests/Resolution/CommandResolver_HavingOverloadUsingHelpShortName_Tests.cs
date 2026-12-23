using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// When one of the commands with the same name uses the short name of the help option and matches, it runs.
/// </summary>
public class CommandResolver_HavingOverloadUsingHelpShortName_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingOverloadUsingHelpShortName_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(ConnectCommand)));
		metadataContext.Commands.Add(new CommandMetadata(typeof(LocalConnectCommand)));
		metadataContext.Commands.Add(new CommandMetadata(typeof(HelpCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["connect", "-h", "db1"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheCommandUsingTheShortNameIsChosen()
	{
		commandBinding.Command.Type.Should().Be(typeof(ConnectCommand));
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

	[NamedCommand("connect")]
	private class LocalConnectCommand : IConsoleCommand
	{
		[NamedParameter("port", IsMandatory = false)]
		public int Port { get; set; }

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