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
/// The help of a command shows the value name of a parameter, as written, instead of its type.
/// </summary>
[Collection(nameof(ProcessStateCollection))]
public class HelpCommand_HavingValueNames_Tests : IAsyncLifetime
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
	public void WhenRun_ThenTheValueNameOfAnOptionIsShownInsteadOfItsType()
	{
		string line = FindLine("--date");

		line.Should().Contain(" yyyy-MM-dd ")
			.And.NotContain(" date ");
	}

	[Fact]
	public void WhenRun_ThenTheValueNameOfACollectionNamesTheWholeValue()
	{
		string line = FindLine("--holidays");

		line.Should().Contain(" yyyy-MM-dd,... ")
			.And.NotContain("list-of-");
	}

	[Fact]
	public void WhenRun_ThenTheValueNameOfAnOperandIsShownInsteadOfItsType()
	{
		string line = FindLine("1");

		line.Should().Contain(" <path> ")
			.And.NotContain(" text ");
	}

	[Fact]
	public void WhenRun_ThenTheTypeOfAParameterWithoutValueNameIsShown()
	{
		string line = FindLine("--count");

		line.Should().Contain(" integer ");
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
		[NamedParameter("date", ValueName = "yyyy-MM-dd", Description = "x")]
		public DateOnly Date { get; set; }

		[NamedParameter("holidays", IsMandatory = false, ValueName = "yyyy-MM-dd,...", Description = "x")]
		public DateOnly[] Holidays { get; set; }

		[NamedParameter("count", IsMandatory = false, Description = "x")]
		public int Count { get; set; }

		[AnonymousParameter(Order = 1, ValueName = "<path>", Description = "x")]
		public string Path { get; set; }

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