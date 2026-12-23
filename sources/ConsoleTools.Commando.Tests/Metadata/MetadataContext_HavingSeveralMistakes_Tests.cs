using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Metadata;

/// <summary>
/// All the mistakes are reported at once, so that they can be fixed together.
/// </summary>
public class MetadataContext_HavingSeveralMistakes_Tests
{
	private readonly Exception exception;

	public MetadataContext_HavingSeveralMistakes_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(PriceCommand)));
		metadataContext.Commands.Add(new CommandMetadata(typeof(CopyCommand)));

		try
		{
			metadataContext.Freeze();
		}
		catch (Exception ex)
		{
			exception = ex;
		}
	}

	[Fact]
	public void WhenFrozen_ThenTheMistakesOfAllTheCommandsAreReported()
	{
		exception.As<CommandDeclarationException>().Errors.Should().Equal(
			$"{typeof(PriceCommand).FullName}: the properties Value and Volume have the same short name 'v'.",
			$"{typeof(CopyCommand).FullName}: the properties Source and Destination have the same name \"path\".",
			$"{typeof(CopyCommand).FullName}: the operand File has no Order. Set its Order to its position among the operands, starting at 1.");
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand
	{
		[NamedParameter("value", ShortName = 'v')]
		public int Value { get; set; }

		[NamedParameter("volume", ShortName = 'v')]
		public int Volume { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	[NamedCommand("copy")]
	private class CopyCommand : IConsoleCommand
	{
		[NamedParameter("path")]
		public string Source { get; set; }

		[NamedParameter("path")]
		public string Destination { get; set; }

		[AnonymousParameter]
		public string File { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}