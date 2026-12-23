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
/// The help of a command shows the default value of an optional parameter at the end of its description.
/// </summary>
[Collection(nameof(ProcessStateCollection))]
public class HelpCommand_HavingDefaultValues_Tests : IAsyncLifetime
{
	private readonly StringWriter outputWriter = new();

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;

		MetadataContext metadataContext = new();
		metadataContext.LoadFromAssemblyContaining<MetadataContext>();
		metadataContext.Commands.Add(new CommandMetadata(typeof(SessionsCommand)));

		PosixSyntax cliSyntax = new();
		ValueConverter valueConverter = new();
		HelpCommandFactory commandFactory = new(metadataContext, cliSyntax, valueConverter);
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		TextWriterConsoleOutput consoleOutput = new(outputWriter, TextWriter.Null);
		CommandExecutor commandExecutor = new(metadataContext, commandFactory, valueConverter, cliSyntax, consoleOutput);
		Application application = new(cliSyntax, commandResolver, commandExecutor, metadataContext, consoleOutput) { Name = "app" };
		commandFactory.Application = application;

		string[] args = ["help", "sessions"];
		await application.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenRun_ThenTheDefaultValueOfAnOptionFollowsItsDescription()
	{
		string line = FindLine("--sessions");

		line.TrimEnd().Should().EndWith(" The sessions. (default: all sessions)");
	}

	[Fact]
	public void WhenRun_ThenTheDefaultValueOfAnOptionWithoutDescriptionIsShownAlone()
	{
		string line = FindLine("--limit");

		line.Should().MatchRegex(@" integer +\(default: 10\) *$");
	}

	[Fact]
	public void WhenRun_ThenTheDefaultValueOfAnOperandFollowsItsDescription()
	{
		string line = FindLine("1");

		line.TrimEnd().Should().EndWith(" The market. (default: forex)");
	}

	[Fact]
	public void WhenRun_ThenNoDefaultValueIsShownForAParameterWithoutOne()
	{
		string line = FindLine("--date");

		line.Should().NotContain("(default:");
	}

	private string FindLine(string parameterName)
	{
		return outputWriter.ToString()
			.Split(Environment.NewLine)
			.Single(x => x.TrimStart().StartsWith(parameterName + " "));
	}

	[NamedCommand("sessions")]
	private class SessionsCommand : IConsoleCommand
	{
		[NamedParameter("date", Description = "The day.")]
		public DateOnly Date { get; set; }

		[NamedParameter("sessions", IsMandatory = false, DefaultValueText = "all sessions", Description = "The sessions.")]
		public string[] Sessions { get; set; }

		[NamedParameter("limit", IsMandatory = false, DefaultValueText = "10")]
		public int Limit { get; set; }

		[AnonymousParameter(Order = 1, IsMandatory = false, DefaultValueText = "forex", Description = "The market.")]
		public string Market { get; set; }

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