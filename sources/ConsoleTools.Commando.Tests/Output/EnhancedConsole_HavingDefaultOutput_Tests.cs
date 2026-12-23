using DustInTheWind.ConsoleTools.Commando.Output;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Output;

/// <summary>
/// An enhanced console created without an output, like a view derived from <see cref="ViewBase{TViewModel}"/>, writes
/// to the console of the process until it is given another output.
/// </summary>
public class EnhancedConsole_HavingDefaultOutput_Tests
{
	private readonly EnhancedConsole enhancedConsole = new();

	[Fact]
	public void WhenCreated_ThenItWritesToTheConsoleOfTheProcess()
	{
		enhancedConsole.ConsoleOutput.Should().BeOfType<SystemConsoleOutput>();
	}

	[Fact]
	public void WhenCreated_ThenANullOutputIsRefused()
	{
		Action action = () => enhancedConsole.ConsoleOutput = null;

		action.Should().Throw<ArgumentNullException>();
	}
}