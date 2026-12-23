using System.Text;
using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Execution;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Execution;

/// <summary>
/// The values are converted to the types of the properties before the command is executed: a number, an encoding by its
/// name, a flag given without a value, a text operand.
/// </summary>
public class CommandExecutor_HavingValuesOfSeveralTypes_Tests : IAsyncLifetime
{
	private readonly CommandFactoryStub commandFactory = new();

	public async ValueTask InitializeAsync()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(ReadCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		TextWriterConsoleOutput consoleOutput = new(TextWriter.Null);
		CommandExecutor commandExecutor = new(metadataContext, commandFactory, new ValueConverter(), cliSyntax, consoleOutput);

		string[] args = ["read", "--lines", "-5", "--encoding", "utf-8", "--force", "notes.txt"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);
		CommandBinding commandBinding = commandResolver.Resolve(commandLine);

		await commandExecutor.ExecuteAsync(commandBinding);
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenExecuted_ThenTheNumberIsConverted()
	{
		ReadCommand readCommand = (ReadCommand)commandFactory.CreatedCommand;
		readCommand.Lines.Should().Be(-5);
	}

	[Fact]
	public void WhenExecuted_ThenTheEncodingIsFoundByItsName()
	{
		ReadCommand readCommand = (ReadCommand)commandFactory.CreatedCommand;
		readCommand.Encoding.WebName.Should().Be("utf-8");
	}

	[Fact]
	public void WhenExecuted_ThenTheFlagGivenWithoutValueIsTrue()
	{
		ReadCommand readCommand = (ReadCommand)commandFactory.CreatedCommand;
		readCommand.Force.Should().BeTrue();
	}

	[Fact]
	public void WhenExecuted_ThenTheOperandIsSet()
	{
		ReadCommand readCommand = (ReadCommand)commandFactory.CreatedCommand;
		readCommand.File.Should().Be("notes.txt");
	}

	[Fact]
	public void WhenExecuted_ThenTheCommandIsExecutedWithTheValues()
	{
		ReadCommand readCommand = (ReadCommand)commandFactory.CreatedCommand;
		readCommand.LinesWhenExecuted.Should().Be(-5);
	}

	[NamedCommand("read")]
	private class ReadCommand : IConsoleCommand
	{
		[NamedParameter("lines")]
		public int Lines { get; set; }

		[NamedParameter("encoding")]
		public Encoding Encoding { get; set; }

		[NamedParameter("force", IsMandatory = false)]
		public bool Force { get; set; }

		[AnonymousParameter(Order = 1)]
		public string File { get; set; }

		public int? LinesWhenExecuted { get; private set; }

		public Task Execute()
		{
			LinesWhenExecuted = Lines;
			return Task.CompletedTask;
		}
	}
}