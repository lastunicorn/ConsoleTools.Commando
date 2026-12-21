// ConsoleTools.Commando
// Copyright (C) 2022-2024 Dust in the Wind
//
// This program is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
//
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
//
// You should have received a copy of the GNU General Public License
// along with this program.  If not, see <http://www.gnu.org/licenses/>.

using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using FluentAssertions;
using Xunit;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Routing;

public class CommandRouter_HavingNamedCommandWithTwoOperands_Tests : IAsyncLifetime
{
    private readonly CommandFactoryStub commandFactory = new();
    private CommandCreatedEventArgs commandCreatedEventArgs;

    public async Task InitializeAsync()
    {
        MetadataContext metadataContext = new();
        metadataContext.Commands.Add(new CommandMetadata(typeof(CopyCommand)));

        CommandRouter commandRouter = new(metadataContext, commandFactory);
        commandRouter.CommandCreated += (_, e) => commandCreatedEventArgs = e;

        string[] args = { "copy", "source.txt", "destination.txt" };
        XCommand xCommand = new CliSyntax().Parse(args);

        await commandRouter.Execute(xCommand);
    }

    public Task DisposeAsync()
    {
        return Task.CompletedTask;
    }

    [Fact]
    public void WhenExecuted_ThenTheFirstOperandIsSet()
    {
        CopyCommand copyCommand = (CopyCommand)commandFactory.CreatedCommand;
        copyCommand.Source.Should().Be("source.txt");
    }

    [Fact]
    public void WhenExecuted_ThenTheSecondOperandIsSet()
    {
        CopyCommand copyCommand = (CopyCommand)commandFactory.CreatedCommand;
        copyCommand.Destination.Should().Be("destination.txt");
    }

    [Fact]
    public void WhenExecuted_ThenNoOperandRemainsUnused()
    {
        commandCreatedEventArgs.UnusedOperands.Should().BeEmpty();
    }

    [NamedCommand("copy")]
    private class CopyCommand : IConsoleCommand
    {
        [AnonymousParameter(Order = 1)]
        public string Source { get; set; }

        [AnonymousParameter(Order = 2)]
        public string Destination { get; set; }

        public Task Execute()
        {
            return Task.CompletedTask;
        }
    }
}
