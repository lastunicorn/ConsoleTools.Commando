using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Metadata;

/// <summary>
/// The same name, short name or order is allowed in two different commands, and an operand's position may be left
/// unused.
/// </summary>
public class MetadataContext_HavingValidCommands_Tests
{
	private readonly MetadataContext metadataContext = new();
	private readonly Exception exception;

	public MetadataContext_HavingValidCommands_Tests()
	{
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
	public void WhenFrozen_ThenNothingIsThrown()
	{
		exception.Should().BeNull();
	}

	[Fact]
	public void WhenFrozen_ThenTheMetadataIsFrozen()
	{
		metadataContext.Commands.IsFrozen.Should().BeTrue();
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand
	{
		[NamedParameter("value", ShortName = 'v')]
		public int Value { get; set; }

		[AnonymousParameter(Order = 1)]
		public string Currency { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	[NamedCommand("copy")]
	private class CopyCommand : IConsoleCommand
	{
		[NamedParameter("value", ShortName = 'v', IsMandatory = false)]
		public bool Verbose { get; set; }

		[AnonymousParameter(Order = 1)]
		public string Source { get; set; }

		[AnonymousParameter(Order = 3, IsMandatory = false)]
		public string Destination { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}