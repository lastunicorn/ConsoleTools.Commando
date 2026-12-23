using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Metadata;

public class MetadataContext_HavingPropertyWithTwoParameterAttributes_Tests
{
	private readonly Exception exception;

	public MetadataContext_HavingPropertyWithTwoParameterAttributes_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(ReadCommand)));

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
	public void WhenFrozen_ThenCommandDeclarationExceptionIsThrown()
	{
		exception.Should().BeOfType<CommandDeclarationException>();
	}

	[Fact]
	public void WhenFrozen_ThenTheErrorNamesTheClassAndTheProperty()
	{
		exception.As<CommandDeclarationException>().Errors.Should().Equal(
			$"{typeof(ReadCommand).FullName}: the property FilePath has several parameter attributes. Give it a single [NamedParameter] or [AnonymousParameter].");
	}

	[NamedCommand("read")]
	private class ReadCommand : IConsoleCommand
	{
		[NamedParameter("file")]
		[AnonymousParameter(Order = 1)]
		public string FilePath { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}