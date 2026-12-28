using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// Of two commands with the same name, the second with a mandatory option more, the second runs when the command line
/// gives that option, since it uses every argument, even when the command line gives every parameter of the first.
/// The first runs when the command line does not give it.
/// </summary>
public class CommandResolver_HavingOverloadWithMandatoryOptionMore_Tests
{
	[Theory]
	[InlineData("bars -d x")]
	[InlineData("bars -d x -t 5m -s 2025-01-01 -e 2025-02-01")]
	public void WhenResolved_ThenACommandLineWithoutTheOptionRunsTheCommandWithoutIt(string commandLine)
	{
		CommandBinding commandBinding = Resolve(commandLine);

		commandBinding.Command.Type.Should().Be(typeof(ListBarsCommand));
	}

	[Theory]
	[InlineData("bars -d x -o y")]
	[InlineData("bars -o y -d x")]
	[InlineData("bars -d x -t 5m -o y")]
	[InlineData("bars -d x -t 5m -s 2025-01-01 -e 2025-02-01 -o y")]
	public void WhenResolved_ThenACommandLineWithTheOptionRunsTheCommandWithIt(string commandLine)
	{
		CommandBinding commandBinding = Resolve(commandLine);

		commandBinding.Command.Type.Should().Be(typeof(ExportBarsCommand));
	}

	[Fact]
	public void WhenResolved_ThenACommandLineWithTheOptionAndAnUnknownOneRunsTheCommandWithTheOption()
	{
		CommandBinding commandBinding = Resolve("bars -d x -o y --vlaue 2");

		commandBinding.Command.Type.Should().Be(typeof(ExportBarsCommand));
	}

	[Fact]
	public void WhenResolved_ThenOnlyTheArgumentsThatTheCommandWithTheOptionDoesNotKnowAreUnknown()
	{
		CommandBinding commandBinding = Resolve("bars -d x -o y --vlaue 2");

		commandBinding.UnknownArguments.Should().Equal("--vlaue", "2");
	}

	private static CommandBinding Resolve(string commandLine)
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(ListBarsCommand)));
		metadataContext.Commands.Add(new CommandMetadata(typeof(ExportBarsCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = commandLine.Split(' ');
		TokenizedCommandLine tokenizedCommandLine = cliSyntax.Tokenize(args);

		return commandResolver.Resolve(tokenizedCommandLine);
	}

	[NamedCommand("bars")]
	private class ListBarsCommand : IConsoleCommand
	{
		[NamedParameter("data", ShortName = 'd')]
		public string Data { get; set; }

		[NamedParameter("timeframe", ShortName = 't', IsMandatory = false)]
		public string Timeframe { get; set; }

		[NamedParameter("start-time", ShortName = 's', IsMandatory = false)]
		public string StartTime { get; set; }

		[NamedParameter("end-time", ShortName = 'e', IsMandatory = false)]
		public string EndTime { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	[NamedCommand("bars")]
	private class ExportBarsCommand : IConsoleCommand
	{
		[NamedParameter("data", ShortName = 'd')]
		public string Data { get; set; }

		[NamedParameter("timeframe", ShortName = 't', IsMandatory = false)]
		public string Timeframe { get; set; }

		[NamedParameter("start-time", ShortName = 's', IsMandatory = false)]
		public string StartTime { get; set; }

		[NamedParameter("end-time", ShortName = 'e', IsMandatory = false)]
		public string EndTime { get; set; }

		[NamedParameter("output", ShortName = 'o')]
		public string Output { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}