using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Execution;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Resolution;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using DustInTheWind.ConsoleTools.Commando.Tests.Execution;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Running;

public class Application_HavingInvalidUnknownArgumentHandling_Tests
{
	private readonly Application application;

	public Application_HavingInvalidUnknownArgumentHandling_Tests()
	{
		MetadataContext metadataContext = new();
		PosixSyntax cliSyntax = new();
		CommandResolver commandResolver = new(metadataContext, cliSyntax);
		TextWriterConsoleOutput consoleOutput = new(TextWriter.Null);
		CommandExecutor commandExecutor = new(metadataContext, new CommandFactoryStub(), new ValueConverter(), cliSyntax, consoleOutput);

		application = new Application(cliSyntax, commandResolver, commandExecutor, metadataContext, consoleOutput);
	}

	[Fact]
	public void WhenCreated_ThenTheUnknownArgumentsAreWarnings()
	{
		application.UnknownArgumentHandling.Should().Be(UnknownArgumentHandling.Warn);
	}

	[Fact]
	public void WhenSetToAnUndefinedValue_ThenArgumentOutOfRangeExceptionIsThrown()
	{
		Action action = () => application.UnknownArgumentHandling = (UnknownArgumentHandling)42;
		action.Should().Throw<ArgumentOutOfRangeException>();
	}
}