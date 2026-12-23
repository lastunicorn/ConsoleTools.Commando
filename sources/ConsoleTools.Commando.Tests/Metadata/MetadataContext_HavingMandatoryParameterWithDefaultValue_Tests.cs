using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Metadata;

/// <summary>
/// The default value is the one of a parameter that the user does not give, so a mandatory parameter cannot have one.
/// </summary>
public class MetadataContext_HavingMandatoryParameterWithDefaultValue_Tests
{
	private readonly Exception exception;

	public MetadataContext_HavingMandatoryParameterWithDefaultValue_Tests()
	{
		MetadataContext metadataContext = new();
		metadataContext.Commands.Add(new CommandMetadata(typeof(SessionsCommand)));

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
	public void WhenFrozen_ThenEachMandatoryParameterWithADefaultValueIsReported()
	{
		string commandName = typeof(SessionsCommand).FullName;

		exception.As<CommandDeclarationException>().Errors.Should().Equal(
			$"{commandName}: the property Date is mandatory and has a DefaultValueText. Remove it, or set IsMandatory = false.",
			$"{commandName}: the property Market is mandatory and has a DefaultValueText. Remove it, or set IsMandatory = false.");
	}

	[NamedCommand("sessions")]
	private class SessionsCommand : IConsoleCommand
	{
		[NamedParameter("date", DefaultValueText = "today")]
		public DateOnly Date { get; set; }

		[NamedParameter("sessions", IsMandatory = false, DefaultValueText = "all sessions")]
		public string[] Sessions { get; set; }

		[AnonymousParameter(Order = 1, DefaultValueText = "forex")]
		public string Market { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}