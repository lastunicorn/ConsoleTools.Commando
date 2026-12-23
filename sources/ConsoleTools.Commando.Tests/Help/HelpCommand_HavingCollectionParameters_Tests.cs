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
/// The help of a command names a collection parameter by the type of its elements, for every collection type that
/// the values can be converted to.
/// </summary>
[Collection(nameof(ProcessStateCollection))]
public class HelpCommand_HavingCollectionParameters_Tests : IAsyncLifetime
{
	private readonly StringWriter outputWriter = new();

	public async ValueTask InitializeAsync()
	{
		Environment.ExitCode = 0;

		MetadataContext metadataContext = new();
		metadataContext.LoadFromAssemblyContaining<MetadataContext>();
		metadataContext.Commands.Add(new CommandMetadata(typeof(ListCommand)));

		PosixSyntax cliSyntax = new();
		ValueConverter valueConverter = new();
		HelpCommandFactory commandFactory = new(metadataContext, cliSyntax, valueConverter);
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		TextWriterConsoleOutput consoleOutput = new(outputWriter, TextWriter.Null);
		CommandExecutor commandExecutor = new(metadataContext, commandFactory, valueConverter, cliSyntax, consoleOutput);
		Application application = new(cliSyntax, commandResolver, commandExecutor, metadataContext, consoleOutput) { Name = "app" };
		commandFactory.Application = application;

		string[] args = ["help", "list"];
		await application.RunAsync(args);
	}

	public ValueTask DisposeAsync()
	{
		Environment.ExitCode = 0;
		return ValueTask.CompletedTask;
	}

	[Theory]
	[InlineData("--names", "list-of-texts")]
	[InlineData("--tags", "list-of-texts")]
	[InlineData("--ids", "list-of-integers")]
	[InlineData("--limits", "list-of-integers")]
	[InlineData("--ratios", "list-of-real")]
	[InlineData("--prices", "list-of-real")]
	[InlineData("--days", "list-of-date")]
	[InlineData("--sides", "list-of-(Long|Short)")]
	[InlineData("--words", "Words")]
	public void WhenRun_ThenTheCollectionIsNamedByTheTypeOfItsElements(string optionName, string expectedTypeName)
	{
		string line = outputWriter.ToString()
			.Split(Environment.NewLine)
			.Single(x => x.TrimStart().StartsWith(optionName + " "));

		line.Should().Contain(" " + expectedTypeName + " ");
	}

	[NamedCommand("list")]
	private class ListCommand : IConsoleCommand
	{
		[NamedParameter("names", IsMandatory = false, Description = "x")]
		public string[] Names { get; set; }

		[NamedParameter("tags", IsMandatory = false, Description = "x")]
		public IEnumerable<string> Tags { get; set; }

		[NamedParameter("ids", IsMandatory = false, Description = "x")]
		public ISet<int> Ids { get; set; }

		[NamedParameter("limits", IsMandatory = false, Description = "x")]
		public List<int?> Limits { get; set; }

		[NamedParameter("ratios", IsMandatory = false, Description = "x")]
		public IReadOnlyList<double> Ratios { get; set; }

		[NamedParameter("prices", IsMandatory = false, Description = "x")]
		public List<decimal> Prices { get; set; }

		[NamedParameter("days", IsMandatory = false, Description = "x")]
		public DateOnly[] Days { get; set; }

		[NamedParameter("sides", IsMandatory = false, Description = "x")]
		public HashSet<Side?> Sides { get; set; }

		[NamedParameter("words", IsMandatory = false, Description = "x")]
		public Words Words { get; set; }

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

	/// <summary>
	/// A collection of texts that is none of the collection types the values can be converted to.
	/// </summary>
	private class Words : List<string>
	{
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