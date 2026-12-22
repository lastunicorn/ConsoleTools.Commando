using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;
using Xunit;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing.CommandParserTests.FlagAndOption;

public class CommandParser_HavingTwoCollapsedFlagsWithValueUsingSpace_Tests
{
    private readonly XCommand xCommand;

    public CommandParser_HavingTwoCollapsedFlagsWithValueUsingSpace_Tests()
    {
        // The second flag ("g") is interpreted, for now, as being an ordinary option. The "value1" being its value.
        // Another possible way to interpret these arguments is as being two flags and an operand.

        // To decide between the two possibilities the algorithm needs additional information about "g":
        // - If "g" is a bool => In this case it is a flag and "value1" is an operand.
        // - If "g" is NOT a bool => In this case it is a regular option and "value1" is its value.

        // This type of information about "g" will be available later in the execution flow.
        // So, the decision will be taken later.

        string[] args = { "-fg", "value1" };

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
            new("g", "value1")
        };
        xCommand.NamedArguments.Should().Equal(expected);
    }

    [Fact]
    public void WhenParsed_ThenOperandsListIsEmpty()
    {
        xCommand.UnnamedArguments.Should().BeEmpty();
    }
}