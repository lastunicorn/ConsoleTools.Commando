using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// A syntax that does not implement the help option members has none.
/// </summary>
public class CommandResolver_HavingSyntaxWithoutHelpOption_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingSyntaxWithoutHelpOption_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(ListCommand)));
		metadataContext.Commands.Add(new CommandMetadata(typeof(HelpCommand)));

		SyntaxWithoutHelpOption cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["list", "--help"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheCommandIsChosen()
	{
		commandBinding.Command.Type.Should().Be(typeof(ListCommand));
	}

	[Fact]
	public void WhenResolved_ThenTheHelpOptionIsAnUnknownArgument()
	{
		commandBinding.UnknownArguments.Should().Equal("--help");
	}

	[NamedCommand("list")]
	private class ListCommand : IConsoleCommand
	{
		[NamedParameter("verbose", ShortName = 'v', IsMandatory = false)]
		public bool Verbose { get; set; }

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

	private class SyntaxWithoutHelpOption : ICliSyntax
	{
		private readonly PosixSyntax posixSyntax = new();

		public StringComparer NameComparer => posixSyntax.NameComparer;

		public TokenizedCommandLine Tokenize(IReadOnlyList<string> args)
		{
			return posixSyntax.Tokenize(args);
		}

		public string FormatName(string name)
		{
			return posixSyntax.FormatName(name);
		}

		public string FormatShortName(char shortName)
		{
			return posixSyntax.FormatShortName(shortName);
		}
	}
}