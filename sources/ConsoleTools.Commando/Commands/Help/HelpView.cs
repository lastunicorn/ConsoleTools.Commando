namespace DustInTheWind.ConsoleTools.Commando.Commands.Help;

internal class HelpView : ViewBase<HelpViewModel>
{
	public override void Display(HelpViewModel viewModel)
	{
		if (viewModel.CommandsOverviewInfo != null)
			DisplayCommandsOverview(viewModel);
		else if (viewModel.CommandsFullInfo != null)
			DisplayCommandsDetails(viewModel.CommandsFullInfo);

		if (viewModel.ParsingCulture != null)
		{
			WriteLine();
			WriteValue("Parsing Culture", viewModel.ParsingCulture.Name);
			WriteNote("The numbers and the dates of the command line are read in this culture.");
		}
	}

	private void DisplayCommandsOverview(HelpViewModel viewModel)
	{
		CommandsOverviewControl commandsOverviewControl = new(ConsoleOutput.Out)
		{
			ApplicationName = viewModel.CommandsOverviewInfo.ApplicationName,
			NamedCommands = viewModel.CommandsOverviewInfo.NamedCommands,
			AnonymousCommands = viewModel.CommandsOverviewInfo.AnonymousCommands
		};

		commandsOverviewControl.Display();
	}

	/// <summary>
	/// The commands that share a name are described one after the other, each with its usage.
	/// </summary>
	private void DisplayCommandsDetails(List<CommandFullInfo> commandsFullInfo)
	{
		foreach (CommandFullInfo commandFullInfo in commandsFullInfo)
			DisplayCommandDetails(commandFullInfo);
	}

	private void DisplayCommandDetails(CommandFullInfo commandFullInfo)
	{
		CommandUsageControl commandUsageControl = new(ConsoleOutput.Out)
		{
			Description = commandFullInfo.Description,
			ApplicationName = commandFullInfo.ApplicationName,
			CommandName = commandFullInfo.Name,
			NamedParameters = commandFullInfo.OptionsInfo,
			UnnamedParameters = commandFullInfo.OperandsInfo
		};

		commandUsageControl.Display();
	}
}