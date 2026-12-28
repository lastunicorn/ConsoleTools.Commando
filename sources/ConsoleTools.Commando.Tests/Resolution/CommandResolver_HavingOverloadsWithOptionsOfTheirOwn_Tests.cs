using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Resolution;

/// <summary>
/// Of two commands with the same name, each with an optional option that the other one lacks, the one whose option
/// the command line gives runs. Given both options, each command uses an argument that the other one does not, so
/// neither is the better match, however many arguments each one leaves unknown. Given neither, both use every
/// argument and both are partial matches, and neither command is preferred, so neither is the better match either.
/// </summary>
public class CommandResolver_HavingOverloadsWithOptionsOfTheirOwn_Tests
{
	[Fact]
	public void WhenResolved_ThenTheFlagOfTheFirstCommandRunsTheFirstCommand()
	{
		CommandBinding commandBinding = Resolve("report --data x --pdf");

		commandBinding.Command.Type.Should().Be(typeof(PdfReportCommand));
	}

	[Fact]
	public void WhenResolved_ThenTheOptionOfTheSecondCommandRunsTheSecondCommand()
	{
		CommandBinding commandBinding = Resolve("report --data x --csv out.csv");

		commandBinding.Command.Type.Should().Be(typeof(CsvReportCommand));
	}

	[Theory]
	[InlineData("report --data x --pdf --csv out.csv")]
	[InlineData("report --data x --csv out.csv --pdf")]
	public void WhenResolved_ThenBothOptionsThrowMultipleCommandsMatchException(string commandLine)
	{
		Action action = () => Resolve(commandLine);

		action.Should().Throw<MultipleCommandsMatchException>();
	}

	[Fact]
	public void WhenResolved_ThenNeitherOptionThrowsMultipleCommandsMatchException()
	{
		Action action = () => Resolve("report --data x");

		action.Should().Throw<MultipleCommandsMatchException>();
	}

	private static CommandBinding Resolve(string commandLine)
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(PdfReportCommand)));
		metadataContext.Commands.Add(new CommandMetadata(typeof(CsvReportCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);

		string[] args = commandLine.Split(' ');
		TokenizedCommandLine tokenizedCommandLine = cliSyntax.Tokenize(args);

		return commandResolver.Resolve(tokenizedCommandLine);
	}

	[NamedCommand("report")]
	private class PdfReportCommand : IConsoleCommand
	{
		[NamedParameter("data")]
		public string Data { get; set; }

		[NamedParameter("pdf", IsMandatory = false)]
		public bool Pdf { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	[NamedCommand("report")]
	private class CsvReportCommand : IConsoleCommand
	{
		[NamedParameter("data")]
		public string Data { get; set; }

		[NamedParameter("csv", IsMandatory = false)]
		public string Csv { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}