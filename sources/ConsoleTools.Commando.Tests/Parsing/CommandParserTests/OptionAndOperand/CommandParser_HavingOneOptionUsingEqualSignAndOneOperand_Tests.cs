using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;
using Xunit;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing.CommandParserTests.OptionAndOperand;

public class CommandParser_HavingOneOptionUsingEqualSignAndOneOperand_Tests
{
    private readonly XCommand xCommand;

    public CommandParser_HavingOneOptionUsingEqualSignAndOneOperand_Tests()
    {
        string[] args = { "--name1=value1", "operand1" };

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
            new("name1", "value1")
        };
        xCommand.NamedArguments.Should().Equal(expected);
    }

    [Fact]
    public void WhenParsed_ThenOperandsListContainsTheOperand()
    {
        XArgument[] expected =
        {
            new(null, "operand1")
        };
        xCommand.UnnamedArguments.Should().Equal(expected);
    }
}