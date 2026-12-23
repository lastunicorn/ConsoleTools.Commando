using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// The anonymous command also matches the arguments, if the command name is considered its operand,
/// but the named command must take precedence.
/// </summary>
public class CommandResolver_HavingArgsStartingWithCommandName_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingArgsStartingWithCommandName_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(DummyCommand)));
		metadataContext.Commands.Add(new CommandMetadata(typeof(DefaultCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = { "dummy", "-t", "hello" };
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheNamedCommandIsChosen()
	{
		commandBinding.Command.Type.Should().Be(typeof(DummyCommand));
	}

	[Fact]
	public void WhenResolved_ThenTheOptionIsBound()
	{
		commandBinding.GetOptionValues("text").Should().Equal("hello");
	}

	[Fact]
	public void WhenResolved_ThenNoArgumentIsUnknown()
	{
		commandBinding.UnknownArguments.Should().BeEmpty();
	}

	[NamedCommand("dummy")]
	private class DummyCommand : IConsoleCommand
	{
		[NamedParameter("text", ShortName = 't', IsMandatory = false)]
		public string Text { get; set; }

		[NamedParameter("flag", ShortName = 'f', IsMandatory = false)]
		public bool Flag { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	[AnonymousCommand]
	private class DefaultCommand : IConsoleCommand
	{
		[NamedParameter("text", ShortName = 't')]
		public string Text { get; set; }

		[AnonymousParameter(Order = 1, IsMandatory = false)]
		public string Path { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}