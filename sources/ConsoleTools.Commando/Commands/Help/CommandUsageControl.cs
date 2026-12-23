using System.Text;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Controls.Tables;

namespace DustInTheWind.ConsoleTools.Commando.Commands.Help;

internal class CommandUsageControl(IConsoleWriter writer)
{
	private readonly IConsoleWriter writer = writer ?? throw new ArgumentNullException(nameof(writer));

	public string ApplicationName { get; set; }

	public string CommandName { get; set; }

	public List<CommandParameterInfo> NamedParameters { get; set; }

	public List<CommandParameterInfo> UnnamedParameters { get; set; }

	public string Description { get; set; }

	public void Display()
	{
		if (!string.IsNullOrEmpty(Description))
			DisplayDescription();

		DisplayUsageOverview();

		if (NamedParameters?.Count > 0)
			DisplayOptions();

		if (UnnamedParameters?.Count > 0)
			DisplayOperands();
	}

	private void DisplayDescription()
	{
		writer.WriteLine();
		writer.WriteLine(Description, ConsoleColor.DarkGray);
	}

	private void DisplayUsageOverview()
	{
		writer.WriteLine();
		writer.WriteLine("Usage:", CustomConsole.EmphasizedColor);

		StringBuilder sb = new();
		sb.Append($" {ApplicationName} {CommandName}");

		if (NamedParameters?.Count > 0)
			sb.Append(" [Options]");

		if (UnnamedParameters?.Count > 0)
			sb.Append(" [Operands]");

		writer.WriteLine(sb.ToString());
	}

	private void DisplayOptions()
	{
		writer.WriteLine();
		writer.WriteLine("Options (named arguments):", CustomConsole.EmphasizedColor);

		DataGrid dataGrid = new()
		{
			IsBorderVisible = false,
			MaxWidth = 80
		};

		dataGrid.Columns.Add(new Column
		{
			CellPaddingRight = 0,
			CellContentOverflow = CellContentOverflow.PreserveOverflow
		});
		dataGrid.Columns.Add(new Column
		{
			CellPaddingRight = 0,
			CellContentOverflow = CellContentOverflow.PreserveOverflow
		});
		dataGrid.Columns.Add(new Column
		{
			CellPaddingRight = 0,
			CellContentOverflow = CellContentOverflow.PreserveOverflow
		});
		dataGrid.Columns.Add(new Column
		{
			CellPaddingRight = 0,
			CellContentOverflow = CellContentOverflow.PreserveOverflow
		});
		dataGrid.Columns.Add(new Column
		{
			CellPaddingRight = 0,
			ForegroundColor = ConsoleColor.DarkGray
		});

		foreach (CommandParameterInfo parameter in NamedParameters)
		{
			string fullName = parameter.CommandLineName;
			string shortName = parameter.CommandLineShortName;
			string isOptional = parameter.IsMandatory
				? null
				: "(?)";
			string type = parameter.ParameterType.ToUserFriendlyName();
			string description = parameter.Description;

			dataGrid.Rows.Add(fullName, shortName, isOptional, type, description);
		}

		dataGrid.Render(new ConsoleWriterTablePrinter(writer));
	}

	private void DisplayOperands()
	{
		writer.WriteLine();
		writer.WriteLine("Operands (anonymous arguments):", CustomConsole.EmphasizedColor);

		DataGrid dataGrid = new()
		{
			IsBorderVisible = false,
			MaxWidth = 80
		};

		dataGrid.Columns.Add(new Column
		{
			CellPaddingRight = 0,
			CellContentOverflow = CellContentOverflow.PreserveOverflow
		});
		dataGrid.Columns.Add(new Column
		{
			CellPaddingRight = 0,
			CellContentOverflow = CellContentOverflow.PreserveOverflow
		});
		dataGrid.Columns.Add(new Column
		{
			CellPaddingRight = 0,
			CellContentOverflow = CellContentOverflow.PreserveOverflow
		});
		dataGrid.Columns.Add(new Column
		{
			CellPaddingRight = 0,
			ForegroundColor = ConsoleColor.DarkGray
		});

		foreach (CommandParameterInfo parameter in UnnamedParameters)
		{
			string index = parameter.Order?.ToString();
			string isOptional = parameter.IsMandatory
				? null
				: "(?)";
			string type = parameter.ParameterType.ToUserFriendlyName();
			string description = parameter.Description;

			dataGrid.Rows.Add(index, isOptional, type, description);
		}

		dataGrid.Render(new ConsoleWriterTablePrinter(writer));
	}
}