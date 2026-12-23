using System.Globalization;
using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Execution;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Execution;

/// <summary>
/// The converter given to a parameter by its attribute converts the value before the command is executed.
/// </summary>
public class CommandExecutor_HavingParameterConverter_Tests : IAsyncLifetime
{
	private readonly CommandFactoryStub commandFactory = new();

	public async ValueTask InitializeAsync()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(CopyCommand)));

		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		TextWriterConsoleOutput consoleOutput = new(TextWriter.Null);
		CommandExecutor commandExecutor = new(metadataContext, commandFactory, new ValueConverter(), cliSyntax, consoleOutput);

		string[] args = ["copy", "--size", "2k"];
		TokenizedCommandLine commandLine = cliSyntax.Tokenize(args);
		CommandBinding commandBinding = commandResolver.Resolve(commandLine);

		await commandExecutor.ExecuteAsync(commandBinding);
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
	}

	[Fact]
	public void WhenExecuted_ThenTheValueIsConvertedByTheConverterOfTheParameter()
	{
		CopyCommand copyCommand = (CopyCommand)commandFactory.CreatedCommand;
		copyCommand.Size.Should().Be(2048);
	}

	[NamedCommand("copy")]
	private class CopyCommand : IConsoleCommand
	{
		[NamedParameter("size", Converter = typeof(SizeConverter))]
		public long Size { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	private class SizeConverter : IValueConverter
	{
		public object Convert(string value, Type type, CultureInfo culture)
		{
			return value.EndsWith('k')
				? long.Parse(value[..^1], culture) * 1024
				: long.Parse(value, culture);
		}
	}
}