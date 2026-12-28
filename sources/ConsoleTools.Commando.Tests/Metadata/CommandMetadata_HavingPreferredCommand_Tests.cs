using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Metadata;

/// <summary>
/// A command is preferred when its command attribute, named or anonymous, sets IsPreferred. It is not by default, nor
/// when it has no command attribute.
/// </summary>
public class CommandMetadata_HavingPreferredCommand_Tests
{
	[Theory]
	[InlineData(typeof(PreferredNamedCommand))]
	[InlineData(typeof(PreferredAnonymousCommand))]
	public void WhenCreatedForAPreferredCommand_ThenItIsPreferred(Type commandType)
	{
		CommandMetadata commandMetadata = new(commandType);
		commandMetadata.IsPreferred.Should().BeTrue();
	}

	[Theory]
	[InlineData(typeof(NamedCommand))]
	[InlineData(typeof(CommandWithoutAttribute))]
	public void WhenCreatedForAnotherCommand_ThenItIsNotPreferred(Type commandType)
	{
		CommandMetadata commandMetadata = new(commandType);
		commandMetadata.IsPreferred.Should().BeFalse();
	}

	[NamedCommand("sessions", IsPreferred = true)]
	private class PreferredNamedCommand : IConsoleCommand
	{
		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	[AnonymousCommand(IsPreferred = true)]
	private class PreferredAnonymousCommand : IConsoleCommand
	{
		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	[NamedCommand("sessions")]
	private class NamedCommand : IConsoleCommand
	{
		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	private class CommandWithoutAttribute : IConsoleCommand
	{
		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}
}