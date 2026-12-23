using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Setup;

/// <summary>
/// The commands of the assembly that contains the type argument are registered. The test assembly holds the command
/// of this class, declared with a mistake, so that building the application reports it.
/// </summary>
public class ApplicationBuilder_HavingAssemblyGivenByTypeArgument_Tests
{
	private readonly Exception exception;

	public ApplicationBuilder_HavingAssemblyGivenByTypeArgument_Tests()
	{
		ApplicationBuilderStub applicationBuilder = new ApplicationBuilderStub()
			.RegisterCommandsFromAssemblyContaining<PriceCommand>();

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
	public void WhenBuilt_ThenTheCommandsOfTheAssemblyAreRegistered()
	{
		exception.As<CommandDeclarationException>().Errors.Should().Contain(
			$"{typeof(PriceCommand).FullName}: the operand Value has no Order. Set its Order to its position among the operands, starting at 1.");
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