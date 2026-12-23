using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

/// <summary>
/// A mistake in the declaration of a command fails when the application is built. The test assembly holds the
/// command of this class, among others declared with mistakes on purpose.
/// </summary>
public class ApplicationBuilder_HavingInvalidCommand_Tests
{
	private readonly ApplicationBuilderStub applicationBuilder;
	private readonly Exception exception;

	public ApplicationBuilder_HavingInvalidCommand_Tests()
	{
		applicationBuilder = new ApplicationBuilderStub()
			.RegisterCommandsFromAssemblyContaining(typeof(PriceCommand));

		try
		{
			applicationBuilder.Build();
		}
		catch (Exception ex)
		{
			exception = ex;
		}
	}

	[Fact]
	public void WhenBuilt_ThenCommandDeclarationExceptionIsThrown()
	{
		exception.Should().BeOfType<CommandDeclarationException>();
	}

	[Fact]
	public void WhenBuilt_ThenTheMistakeOfTheCommandIsReported()
	{
		exception.As<CommandDeclarationException>().Errors.Should().Contain(
			$"{typeof(PriceCommand).FullName}: the operand Value has no Order. Set its Order to its position among the operands, starting at 1.");
	}

	[Fact]
	public void WhenBuilt_ThenTheContainerIsNotBuilt()
	{
		applicationBuilder.Registrations.Should().BeNull();
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand
	{
		[AnonymousParameter]
		public int Value { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}