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
/// The list of the commands names once the commands that share a name, with the description of each one.
/// </summary>
[Collection(nameof(ProcessStateCollection))]
public class HelpCommand_HavingOverloadsWithoutCommandName_Tests : IAsyncLifetime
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

		string[] args = ["help"];
		await application.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenRun_ThenTheNameIsListedOnce()
	{
		string[] lines = GetLines();

		lines.Count(x => x.TrimStart().StartsWith("bars ")).Should().Be(1);
	}

	[Fact]
	public void WhenRun_ThenTheDescriptionOfEachCommandIsWritten()
	{
		string output = outputWriter.ToString();

		output.Should().Contain("List the bars.").And.Contain("Export the bars.");
	}

	private string[] GetLines()
	{
		return outputWriter.ToString().Split(Environment.NewLine);
	}

	[NamedCommand("bars", Description = "List the bars.")]
	private class ListBarsCommand : IConsoleCommand
	{
		[NamedParameter("data", ShortName = 'd')]
		public string Data { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	[NamedCommand("bars", Description = "Export the bars.")]
	private class ExportBarsCommand : IConsoleCommand
	{
		[NamedParameter("data", ShortName = 'd')]
		public string Data { get; set; }

		[NamedParameter("output", ShortName = 'o')]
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