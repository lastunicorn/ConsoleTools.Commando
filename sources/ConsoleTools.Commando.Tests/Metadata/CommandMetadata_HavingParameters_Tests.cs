using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Metadata;

public class CommandMetadata_HavingParameters_Tests
{
	private readonly CommandMetadata commandMetadata = new(typeof(PriceCommand));

	[Fact]
	public void WhenParametersAreEnumeratedTwice_ThenTheSameObjectsAreReturned()
	{
		List<ParameterMetadata> firstParameters = commandMetadata.EnumerateParameters().ToList();
		List<ParameterMetadata> secondParameters = commandMetadata.EnumerateParameters().ToList();

		secondParameters.Should().HaveCount(2)
			.And.ContainInOrder(firstParameters);
	}

	[Fact]
	public void WhenParametersAreEnumerated_ThenThePropertiesWithoutParameterAttributeAreLeftOut()
	{
		IEnumerable<string> names = commandMetadata.EnumerateParameters().Select(x => x.Name);
		names.Should().Equal("value", "currency");
	}

	[NamedCommand("price")]
	private class PriceCommand : IConsoleCommand
	{
		[NamedParameter("value")]
		public int Value { get; set; }

		[NamedParameter("currency")]
		public string Currency { get; set; }

		public string Total { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}