using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;
using Xunit;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing.CommandParserTests.Operands;

public class CommandParser_HavingTwoOperands_Tests
{
    private readonly XCommand xCommand;

    public CommandParser_HavingTwoOperands_Tests()
    {
        // If the "--" is omitted, the first operand ("operand1") is interpreted as
        // being the command name.

        string[] args = { "--", "operand1", "operand2" };

        CliSyntax cliSyntax = new();
        xCommand = cliSyntax.Parse(args);
    }

    [Fact]
    public void WhenParsed_ThenGenericCommandContainsNullVerb()
    {
        xCommand.Name.Should().BeNull();
    }

    [Fact]
    public void WhenParsed_ThenOptionsListIsEmpty()
    {
        xCommand.NamedArguments.Should().BeEmpty();
    }

    [Fact]
    public void WhenParsed_ThenOperandsListContainsTwoOperands()
    {
        XArgument[] expected =
        {
            new(null, "operand1"),
            new(null, "operand2")
        };
        xCommand.UnnamedArguments.Should().Equal(expected);
    }
}