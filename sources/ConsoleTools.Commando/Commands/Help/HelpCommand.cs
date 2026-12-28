using System.Globalization;
using DustInTheWind.ConsoleTools.Commando.Conversion;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Syntax;

namespace DustInTheWind.ConsoleTools.Commando.Commands.Help;

[HelpCommand("help", Description = "Display more details about the available commands.")]
internal class HelpCommand : IConsoleCommand<HelpViewModel>
{
	private readonly MetadataContext metadataContext;
	private readonly Application application;
	private readonly ICliSyntax cliSyntax;
	private readonly ValueConverter valueConverter;

	[AnonymousParameter(DisplayName = "command name", Order = 1, IsMandatory = false, Description = "The name of the command for which to display detailed help information.")]
	public string CommandName { get; set; }

	public HelpCommand(MetadataContext metadataContext, Application application, ICliSyntax cliSyntax, ValueConverter valueConverter)
	{
		this.metadataContext = metadataContext ?? throw new ArgumentNullException(nameof(metadataContext));
		this.application = application ?? throw new ArgumentNullException(nameof(application));
		this.cliSyntax = cliSyntax ?? throw new ArgumentNullException(nameof(cliSyntax));
		this.valueConverter = valueConverter ?? throw new ArgumentNullException(nameof(valueConverter));
	}

	public Task<HelpViewModel> Execute()
	{
		HelpViewModel viewModel = new();

		if (CommandName == null)
		{
			viewModel.CommandsOverviewInfo = GetAllCommandsOverview();
			viewModel.ParsingCulture = GetParsingCulture();
		}
		else
		{
			viewModel.CommandsFullInfo = GetCommandsFullInfo(CommandName);
		}

		return Task.FromResult(viewModel);
	}

	/// <summary>
	/// Several commands can share the name: each one is described, since the options that the command line gives
	/// choose the one that runs.
	/// </summary>
	private List<CommandFullInfo> GetCommandsFullInfo(string commandName)
	{
		List<CommandFullInfo> commandsFullInfo = metadataContext.Commands.GetAllByName(commandName, cliSyntax.NameComparer)
			.Select(CreateCommandFullInfo)
			.ToList();

		if (commandsFullInfo.Count == 0)
			throw new CommandNotFoundException(commandName);

		return commandsFullInfo;
	}

	private CommandFullInfo CreateCommandFullInfo(CommandMetadata commandMetadata)
	{
		return new CommandFullInfo
		{
			Name = commandMetadata.Name,
			Description = commandMetadata.DescriptionLines.ToList(),
			ApplicationName = application.Name,
			OptionsInfo = commandMetadata.EnumerateParameters()
				.Where(x => x.Order == null)
				.Select(x => new CommandParameterInfo(x, cliSyntax))
				.ToList(),
			OperandsInfo = commandMetadata.EnumerateParameters()
				.Where(x => x.Order != null)
				.Select(x => new CommandParameterInfo(x, cliSyntax))
				.ToList()
		};
	}

	/// <summary>
	/// The commands that share a name are listed once, with the description of each one.
	/// </summary>
	private CommandsOverviewInfo GetAllCommandsOverview()
	{
		return new CommandsOverviewInfo
		{
			ApplicationName = application.Name,
			NamedCommands = metadataContext.Commands.GetNamed()
				.GroupBy(x => x.Name, cliSyntax.NameComparer)
				.Select(x => new CommandShortInfo(x))
				.ToList(),
			AnonymousCommands = metadataContext.Commands.GetAllAnonymous()
				.Select(x => new CommandShortInfo(x))
				.ToList()
		};
	}

	/// <summary>
	/// The invariant culture reads the values the same way everywhere, so it is not worth a mention.
	/// </summary>
	private CultureInfo GetParsingCulture()
	{
		CultureInfo culture = valueConverter.Culture;

		return culture.Equals(CultureInfo.InvariantCulture)
			? null
			: culture;
	}
}