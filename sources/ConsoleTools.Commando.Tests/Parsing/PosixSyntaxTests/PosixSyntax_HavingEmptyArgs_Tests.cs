using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing.PosixSyntaxTests;

public class PosixSyntax_HavingEmptyArgs_Tests
{
	private readonly TokenizedCommandLine commandLine;

	public PosixSyntax_HavingEmptyArgs_Tests()
	{
		PosixSyntax posixSyntax = new();
		commandLine = posixSyntax.Tokenize([]);
	}

	[Fact]
	public void WhenTokenized_ThenTheCommandLineIsEmpty()
	{
		commandLine.IsEmpty.Should().BeTrue();
	}
}