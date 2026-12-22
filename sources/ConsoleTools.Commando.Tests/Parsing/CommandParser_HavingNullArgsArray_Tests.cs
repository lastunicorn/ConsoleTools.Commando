using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;
using Xunit;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Parsing;

public class CommandParser_HavingNullArgsArray_Tests
{
    private readonly XCommand xCommand;

    public CommandParser_HavingNullArgsArray_Tests()
    {
        CliSyntax cliSyntax = new();
        xCommand = cliSyntax.Parse(null);
    }

    [Fact]
    public void WhenParsed_ThenGenericCommandContainsNullVerb()
    {
        xCommand.Name.Should().BeNull();
    }

    [Fact]
    public void WhenParsed_ThenGenericCommandContainsEmptyOptionsList()
    {
        xCommand.NamedArguments.Should().BeEmpty();
    }

    [Fact]
    public void WhenParsed_ThenGenericCommandContainsEmptyOperandsList()
    {
        xCommand.UnnamedArguments.Should().BeEmpty();
    }
}