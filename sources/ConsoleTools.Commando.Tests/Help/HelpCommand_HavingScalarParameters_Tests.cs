using System.Text;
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
/// The help of a command names the type of each parameter in a word that the user can read, instead of its .NET name,
/// and an enum by its values.
/// </summary>
[Collection(nameof(ProcessStateCollection))]
public class HelpCommand_HavingScalarParameters_Tests : IAsyncLifetime
{
	private readonly StringWriter outputWriter = new();

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;

		MetadataContext metadataContext = new();
		metadataContext.LoadFromAssemblyContaining<MetadataContext>();
		metadataContext.Commands.Add(new CommandMetadata(typeof(TradeCommand)));

		PosixSyntax cliSyntax = new();
		ValueConverter valueConverter = new();
		HelpCommandFactory commandFactory = new(metadataContext, cliSyntax, valueConverter);
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		TextWriterConsoleOutput consoleOutput = new(outputWriter, TextWriter.Null);
		CommandExecutor commandExecutor = new(metadataContext, commandFactory, valueConverter, cliSyntax, consoleOutput);
		Application application = new(cliSyntax, commandResolver, commandExecutor, metadataContext, consoleOutput) { Name = "app" };
		commandFactory.Application = application;

		string[] args = ["help", "trade"];
		await application.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Theory]
	[InlineData("--symbol", "text")]
	[InlineData("--count", "integer")]
	[InlineData("--lots", "integer")]
	[InlineData("--offset", "integer")]
	[InlineData("--ratio", "real")]
	[InlineData("--price", "real")]
	[InlineData("--limit", "real")]
	[InlineData("--force", "flag")]
	[InlineData("--separator", "character")]
	[InlineData("--day", "date")]
	[InlineData("--start", "time")]
	[InlineData("--time", "date-time")]
	[InlineData("--stamp", "date-time-with-offset")]
	[InlineData("--duration", "duration")]
	[InlineData("--encoding", "encoding")]
	[InlineData("--id", "guid")]
	[InlineData("--source", "Uri")]
	public void WhenRun_ThenTheTypeIsNamedInAWord(string optionName, string expectedTypeName)
	{
		string line = FindLine(optionName);

		line.Should().Contain(" " + expectedTypeName + " ");
	}

	[Theory]
	[InlineData("--side", "Long|Short")]
	[InlineData("--last-side", "Long|Short")]
	[InlineData("--access", "None|Read|Write|Execute")]
	public void WhenRun_ThenTheEnumIsNamedByItsValues(string optionName, string expectedTypeName)
	{
		string line = FindLine(optionName);

		line.Should().Contain(" " + expectedTypeName + " ");
	}

	private string FindLine(string optionName)
	{
		return outputWriter.ToString()
			.Split(Environment.NewLine)
			.Single(x => x.TrimStart().StartsWith(optionName + " "));
	}

	[NamedCommand("trade")]
	private class TradeCommand : IConsoleCommand
	{
		[NamedParameter("symbol", IsMandatory = false, Description = "x")]
		public string Symbol { get; set; }

		[NamedParameter("count", IsMandatory = false, Description = "x")]
		public long Count { get; set; }

		[NamedParameter("lots", IsMandatory = false, Description = "x")]
		public byte Lots { get; set; }

		[NamedParameter("offset", IsMandatory = false, Description = "x")]
		public sbyte Offset { get; set; }

		[NamedParameter("ratio", IsMandatory = false, Description = "x")]
		public double Ratio { get; set; }

		[NamedParameter("price", IsMandatory = false, Description = "x")]
		public decimal Price { get; set; }

		[NamedParameter("limit", IsMandatory = false, Description = "x")]
		public decimal? Limit { get; set; }

		[NamedParameter("force", IsMandatory = false, Description = "x")]
		public bool Force { get; set; }

		[NamedParameter("separator", IsMandatory = false, Description = "x")]
		public char Separator { get; set; }

		[NamedParameter("day", IsMandatory = false, Description = "x")]
		public DateOnly Day { get; set; }

		[NamedParameter("start", IsMandatory = false, Description = "x")]
		public TimeOnly Start { get; set; }

		[NamedParameter("time", IsMandatory = false, Description = "x")]
		public DateTime Time { get; set; }

		[NamedParameter("stamp", IsMandatory = false, Description = "x")]
		public DateTimeOffset Stamp { get; set; }

		[NamedParameter("duration", IsMandatory = false, Description = "x")]
		public TimeSpan Duration { get; set; }

		[NamedParameter("encoding", IsMandatory = false, Description = "x")]
		public Encoding Encoding { get; set; }

		[NamedParameter("id", IsMandatory = false, Description = "x")]
		public Guid Id { get; set; }

		[NamedParameter("source", IsMandatory = false, Description = "x")]
		public Uri Source { get; set; }

		[NamedParameter("side", IsMandatory = false, Description = "x")]
		public Side Side { get; set; }

		[NamedParameter("last-side", IsMandatory = false, Description = "x")]
		public Side? LastSide { get; set; }

		[NamedParameter("access", IsMandatory = false, Description = "x")]
		public Access Access { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	private enum Side
	{
		Long,
		Short
	}

	[Flags]
	private enum Access
	{
		None = 0,
		Read = 1,
		Write = 2,
		Execute = 4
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