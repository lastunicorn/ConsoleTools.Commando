using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;
using Xunit;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing.CommandParserTests.Flags;

public class CommandParser_HavingTwoCollapsedFlags_Tests
{
    private readonly XCommand xCommand;

    public CommandParser_HavingTwoCollapsedFlags_Tests()
    {
        string[] args = { "-fg" };

        CliSyntax cliSyntax = new();
        xCommand = cliSyntax.Parse(args);
    }

    [Fact]
    public void WhenParsed_ThenGenericCommandContainsNullVerb()
    {
        xCommand.Name.Should().BeNull();
    }

    [Fact]
    public void WhenParsed_ThenOptionsListContainsTheTwoFlags()
    {
        XArgument[] expected =
        {
            new("f", null),
            new("g", null)
        };
        xCommand.NamedArguments.Should().Equal(expected);
    }

    [Fact]
    public void WhenParsed_ThenOperandsListIsEmpty()
    {
        xCommand.UnnamedArguments.Should().BeEmpty();
    }
}