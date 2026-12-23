using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// A short option that takes a value takes the text after it as typed, separator included.
/// </summary>
public class CommandResolver_HavingShortOptionWithTextContainingSeparator_Tests
{
	private readonly CommandBinding commandBinding;

	public CommandResolver_HavingShortOptionWithTextContainingSeparator_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(HeadCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = ["head", "-Dkey=value"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);

		commandBinding = commandResolver.Resolve(commandLine);
	}

	[Fact]
	public void WhenResolved_ThenTheOptionTakesTheWholeText()
	{
		commandBinding.GetOptionValues("define").Should().Equal("key=value");
	}

	[Fact]
	public void WhenResolved_ThenNoArgumentIsUnknown()
	{
		commandBinding.UnknownArguments.Should().BeEmpty();
	}

	[NamedCommand("head")]
	private class HeadCommand : IConsoleCommand
	{
		[NamedParameter("follow", ShortName = 'f', IsMandatory = false)]
		public bool Follow { get; set; }

		[NamedParameter("lines", ShortName = 'n', IsMandatory = false)]
		public int Lines { get; set; }

		[NamedParameter("define", ShortName = 'D', IsMandatory = false)]
		public string Definition { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}