using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;
using Xunit;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing;

public class CommandParser_HavingOnlyVerb_Tests
{
    [Theory]
    [InlineData("read")]
    [InlineData("write")]
    public void WhenParsed_ThenGenericCommandContainsTheVerb(string verb)
    {
        string[] args = { verb };

        CliSyntax cliSyntax = new();
        XCommand xCommand = cliSyntax.Parse(args);

        xCommand.Name.Should().Be(verb);
    }

    [Theory]
    [InlineData("read")]
    [InlineData("write")]
    public void WhenParsed_ThenGenericCommandContainsEmptyOptionsList(string verb)
    {
        string[] args = { verb };

        CliSyntax cliSyntax = new();
        XCommand xCommand = cliSyntax.Parse(args);

        xCommand.NamedArguments.Should().BeEmpty();
    }

    [Theory]
    [InlineData("read")]
    [InlineData("write")]
    public void WhenParsed_ThenGenericCommandContainsEmptyOperandsList(string verb)
    {
        string[] args = { verb };

        CliSyntax cliSyntax = new();
        XCommand xCommand = cliSyntax.Parse(args);

        xCommand.UnnamedArguments.Should().BeEmpty();
    }
}