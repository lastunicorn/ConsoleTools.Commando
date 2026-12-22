using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Syntax.PosixSyntaxTests;

public class PosixSyntax_HavingNullArgs_Tests
{
	private readonly TokenizedCommandLine commandLine;

	public PosixSyntax_HavingNullArgs_Tests()
	{
		PosixSyntax posixSyntax = new();
		commandLine = posixSyntax.Tokenize(null);
	}

	[Fact]
	public void WhenTokenized_ThenTheCommandLineIsEmpty()
	{
		commandLine.IsEmpty.Should().BeTrue();
	}

	[Fact]
	public void WhenTokenized_ThenTheArgsAreEmpty()
	{
		commandLine.Args.Should().BeEmpty();
	}
}