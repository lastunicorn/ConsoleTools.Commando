using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Execution;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using DustInTheWind.ConsoleTools.Commando.Tests.Running;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Help;

/// <summary>
/// The help of a name that several commands share describes each of them, with its usage and its parameters, so that
/// the user sees the options that choose one or the other.
/// </summary>
[Collection(nameof(ProcessStateCollection))]
public class HelpCommand_HavingOverloads_Tests : IAsyncLifetime
{
	private readonly StringWriter outputWriter = new();

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;

		MetadataContext metadataContext = new();
		metadataContext.LoadFromAssemblyContaining<MetadataContext>();
		metadataContext.Commands.Add(new CommandMetadata(typeof(ListBarsCommand)));
		metadataContext.Commands.Add(new CommandMetadata(typeof(ExportBarsCommand)));

		PosixSyntax cliSyntax = new();
		ValueConverter valueConverter = new();
		HelpCommandFactory commandFactory = new(metadataContext, cliSyntax, valueConverter);
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		TextWriterConsoleOutput consoleOutput = new(outputWriter, TextWriter.Null);
		CommandExecutor commandExecutor = new(metadataContext, commandFactory, valueConverter, cliSyntax, consoleOutput);
		Application application = new(cliSyntax, commandResolver, commandExecutor, metadataContext, consoleOutput) { Name = "app" };
		commandFactory.Application = application;

		string[] args = ["help", "bars"];
		await application.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenRun_ThenTheDescriptionOfEachCommandIsWritten()
	{
		string[] lines = GetLines();

		lines.Should().Contain("List the bars.").And.Contain("Export the bars.");
	}

	[Fact]
	public void WhenRun_ThenEachCommandHasItsUsage()
	{
		string[] lines = GetLines();

		lines.Count(x => x == " app bars [Options]").Should().Be(2);
	}

	[Fact]
	public void WhenRun_ThenTheOptionsOfEachCommandAreListed()
	{
		string[] lines = GetLines();

		lines.Count(x => x.TrimStart().StartsWith("--data ")).Should().Be(2);
	}

	[Fact]
	public void WhenRun_ThenTheOptionOfASingleCommandIsListedWithIt()
	{
		string[] lines = GetLines();

		int exportDescriptionIndex = Array.IndexOf(lines, "Export the bars.");
		int outputLineIndex = Array.FindIndex(lines, x => x.TrimStart().StartsWith("--output "));

		outputLineIndex.Should().BeGreaterThan(exportDescriptionIndex);
	}

	private string[] GetLines()
	{
		return outputWriter.ToString().Split(Environment.NewLine);
	}

	[NamedCommand("bars", Description = "List the bars.")]
	private class ListBarsCommand : IConsoleCommand
	{
		[NamedParameter("data", ShortName = 'd', Description = "x")]
		public string Data { get; set; }

		[NamedParameter("timeframe", ShortName = 't', IsMandatory = false, Description = "x")]
		public string Timeframe { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	[NamedCommand("bars", Description = "Export the bars.")]
	private class ExportBarsCommand : IConsoleCommand
	{
		[NamedParameter("data", ShortName = 'd', Description = "x")]
		public string Data { get; set; }

		[NamedParameter("timeframe", ShortName = 't', IsMandatory = false, Description = "x")]
		public string Timeframe { get; set; }

		[NamedParameter("output", ShortName = 'o', Description = "x")]
		public string Output { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	private class HelpCommandFactory(MetadataContext metadataContext, ICliSyntax cliSyntax, ValueConverter valueConverter) : ICommandFactory
	{
		public Application Application { get; set; }

		public object CreateCommand(CommandMetadata commandMetadata)
		{
			return Activator.CreateInstance(commandMetadata.Type, metadataContext, Application, cliSyntax, valueConverter);
		}

		public object CreateView(Type viewType)
		{
			return Activator.CreateInstance(viewType);
		}
	}
}