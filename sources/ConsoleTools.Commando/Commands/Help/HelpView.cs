namespace DustInTheWind.ConsoleTools.Commando.Commands.Help;

internal class HelpView : ViewBase<HelpViewModel>
{
	public override void Display(HelpViewModel viewModel)
	{
		if (viewModel.CommandsOverviewInfo != null)
			DisplayCommandsOverview(viewModel);
		else if (viewModel.CommandFullInfo != null)
			DisplayCommandDetails(viewModel);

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

	private void DisplayCommandDetails(HelpViewModel viewModel)
	{
		CommandUsageControl commandUsageControl = new(ConsoleOutput.Out)
		{
			Description = viewModel.CommandFullInfo.Description,
			ApplicationName = viewModel.CommandFullInfo.ApplicationName,
			CommandName = viewModel.CommandFullInfo.Name,
			NamedParameters = viewModel.CommandFullInfo.OptionsInfo,
			UnnamedParameters = viewModel.CommandFullInfo.OperandsInfo
		};

		commandUsageControl.Display();
	}
}