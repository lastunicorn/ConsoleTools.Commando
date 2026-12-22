using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;
using Xunit;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing.CommandParserTests.Flags;

public class CommandParser_HavingOnlyOneLongFlag_Tests
{
    private readonly XCommand xCommand;

    public CommandParser_HavingOnlyOneLongFlag_Tests()
    {
        string[] args = { "--flag1" };

        CliSyntax cliSyntax = new();
        xCommand = cliSyntax.Parse(args);
    }

    [Fact]
    public void WhenParsed_ThenGenericCommandContainsNullVerb()
    {
        xCommand.Name.Should().BeNull();
    }

    [Fact]
    public void WhenParsed_ThenOptionsListContainsTheOption()
    {
        XArgument[] expected =
        {
            new("flag1", null)
        };
        xCommand.NamedArguments.Should().Equal(expected);
    }

    [Fact]
    public void WhenParsed_ThenOperandsListIsEmpty()
    {
        xCommand.UnnamedArguments.Should().BeEmpty();
    }
}