using System.Globalization;
using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using FluentAssertions;

namespace DustInTheWind.ConsoleTools.Commando.Tests.Metadata;

/// <summary>
/// The converter given to a parameter must be a value converter that can be created with no arguments.
/// </summary>
public class MetadataContext_HavingInvalidParameterConverters_Tests
{
	private readonly Exception exception;

	public MetadataContext_HavingInvalidParameterConverters_Tests()
	{
		MetadataContext metadataContext = new();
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
	public void WhenFrozen_ThenCommandDeclarationExceptionIsThrown()
	{
		exception.Should().BeOfType<CommandDeclarationException>();
	}

	[Fact]
	public void WhenFrozen_ThenEachInvalidConverterIsReported()
	{
		string commandName = typeof(CopyCommand).FullName;

		exception.As<CommandDeclarationException>().Errors.Should().Equal(
			$"{commandName}: the converter System.String of the property Source does not implement IValueConverter.",
			$"{commandName}: the converter {typeof(AbstractConverter).FullName} of the property Destination cannot be created: it is abstract or generic.",
			$"{commandName}: the converter {typeof(SizeConverter).FullName} of the property Size has no public constructor without parameters.");
	}

	[NamedCommand("copy")]
	private class CopyCommand : IConsoleCommand
	{
		[NamedParameter("source", Converter = typeof(string))]
		public string Source { get; set; }

		[NamedParameter("destination", Converter = typeof(AbstractConverter))]
		public string Destination { get; set; }

		[NamedParameter("size", IsMandatory = false, Converter = typeof(SizeConverter))]
		public long Size { get; set; }

		[NamedParameter("limit", IsMandatory = false, Converter = typeof(LimitConverter))]
		public long Limit { get; set; }

		public Task Execute()
		{
			return Task.CompletedTask;
		}
	}

	private abstract class AbstractConverter : IValueConverter
	{
		public abstract object Convert(string value, Type type, CultureInfo culture);
	}

	private class SizeConverter(int unit) : IValueConverter
	{
		public object Convert(string value, Type type, CultureInfo culture)
		{
			return long.Parse(value, culture) * unit;
		}
	}

	private class LimitConverter : IValueConverter
	{
		public object Convert(string value, Type type, CultureInfo culture)
		{
			return long.Parse(value, culture);
		}
	}
}