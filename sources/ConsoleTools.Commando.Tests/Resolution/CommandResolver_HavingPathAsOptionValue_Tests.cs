using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// With the POSIX syntax, an argument starting with "/" is a word, so an absolute path can be the value of an option.
/// </summary>
public class CommandResolver_HavingPathAsOptionValue_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingPathAsOptionValue_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(TextCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["text", "--value", "/home/me/data"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheOptionTakesThePath()
	{
		commandBinding.GetOptionValues("value").Should().Equal("/home/me/data");
	}

	[Fact]
	public void WhenResolved_ThenNoArgumentIsUnknown()
	{
		commandBinding.UnknownArguments.Should().BeEmpty();
	}

	[NamedCommand("text")]
	private class TextCommand : IConsoleCommand
	{
		[NamedParameter("value", ShortName = 'v')]
		public string Value { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}