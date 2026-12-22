using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;
using Xunit;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing.CommandParserTests.Flags;

public class CommandParser_HavingOnlyOneShortFlag_Tests
{
    private readonly XCommand xCommand;

    public CommandParser_HavingOnlyOneShortFlag_Tests()
    {
        string[] args = { "-f" };

        CliSyntax cliSyntax = new();
        xCommand = cliSyntax.Parse(args);
    }

    [Fact]
    public void WhenParsed_ThenGenericCommandContainsNullVerb()
    {
        xCommand.Name.Should().BeNull();
    }

    [Fact]
    public void WhenParsed_ThenOptionsListContainsTheFlag()
    {
        XArgument[] expected =
        {
            new("f", null)
        };
        xCommand.NamedArguments.Should().Equal(expected);
    }

    [Fact]
    public void WhenParsed_ThenOperandsListIsEmpty()
    {
        xCommand.UnnamedArguments.Should().BeEmpty();
    }
}