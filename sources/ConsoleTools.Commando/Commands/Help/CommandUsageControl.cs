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
			string valueName = GetValueName(parameter);
			string description = GetDescription(parameter);

			dataGrid.Rows.Add(fullName, shortName, isOptional, valueName, description);
		}

		dataGrid.Render(new ConsoleWriterTablePrinter(writer));
	}

	/// <summary>
	/// The value name of the parameter, as written, or else its type, in a word.
	/// </summary>
	private static string GetValueName(CommandParameterInfo parameter)
	{
		return parameter.ValueName ?? parameter.ParameterType.ToUserFriendlyName();
	}

	/// <summary>
	/// The default value of the parameter follows its description.
	/// </summary>
	private static string GetDescription(CommandParameterInfo parameter)
	{
		if (parameter.DefaultValueText == null)
			return parameter.Description;

		string defaultValue = $"(default: {parameter.DefaultValueText})";

		return string.IsNullOrEmpty(parameter.Description)
			? defaultValue
			: parameter.Description + " " + defaultValue;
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
			string valueName = GetValueName(parameter);
			string description = GetDescription(parameter);

			dataGrid.Rows.Add(index, isOptional, valueName, description);
		}

		dataGrid.Render(new ConsoleWriterTablePrinter(writer));
	}
}