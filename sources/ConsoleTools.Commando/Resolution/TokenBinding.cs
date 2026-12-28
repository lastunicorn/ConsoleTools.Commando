using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Syntax;

namespace DustInTheWind.ConsoleTools.Commando.Resolution;

/// <summary>
/// Binds the tokens of a command line to the parameters of one command. An option takes its value according to the
/// type of its parameter: a flag takes only its inline value, any other type takes its inline value or else the next
/// token, whatever it looks like. The words left are the operands, by position. The help option, like <c>--help</c>,
/// acts as a flag of the command when the command declares no parameter with its name, and stops the binding.
/// </summary>
internal class TokenBinding
{
	private readonly string commandName;
	private readonly IReadOnlyList<CommandLineToken> tokens;
	private readonly IReadOnlyList<ParameterMetadata> parameters;
	private readonly ICliSyntax cliSyntax;
	private readonly HelpOption helpOption;
	private readonly List<CommandLineToken> operandTokens = new();
	private readonly List<(int Index, string Text)> unknownArguments = new();

	/// <summary>
	/// The values bound to each parameter, in the order they were given. A flag given without a value has a
	/// <c>null</c> value.
	/// </summary>
	public Dictionary<ParameterMetadata, List<string>> Values { get; } = new();

	/// <summary>
	/// The arguments that no parameter uses, as typed, in the order of the command line.
	/// </summary>
	public IReadOnlyList<string> UnknownArguments { get; private set; } = [];

	/// <summary>
	/// The arguments that no parameter uses, each with the index of its argument, so that two arguments with the same
	/// text are told apart.
	/// </summary>
	public IReadOnlyCollection<(int Index, string Text)> UnknownArgumentPositions => unknownArguments;

	/// <summary>
	/// The option of the command closest to the first unknown option that has one close enough, written as the user
	/// types it, or <c>null</c>.
	/// </summary>
	public string Suggestion { get; private set; }

	/// <summary>
	/// The usage error that stops the tokens from being bound to the command, or <c>null</c> when there is none.
	/// </summary>
	public CommandUsageException Error { get; private set; }

	/// <summary>
	/// Tells if the command line asks for the help of the command, through the help option. Then the binding stops
	/// there: the rest of the command line is not checked.
	/// </summary>
	public bool IsHelpRequested { get; private set; }

	/// <param name="commandName">The name of the command, as typed on the command line.</param>
	/// <param name="tokens">The tokens that follow the command name.</param>
	/// <param name="parameters">The parameters of the command.</param>
	/// <param name="cliSyntax">The syntax of the command line.</param>
	/// <param name="helpOption">The option that asks for the help, or <c>null</c> when there is none.</param>
	public TokenBinding(string commandName, IReadOnlyList<CommandLineToken> tokens, IReadOnlyList<ParameterMetadata> parameters, ICliSyntax cliSyntax, HelpOption helpOption)
	{
		this.commandName = commandName;
		this.tokens = tokens ?? throw new ArgumentNullException(nameof(tokens));
		this.parameters = parameters ?? throw new ArgumentNullException(nameof(parameters));
		this.cliSyntax = cliSyntax ?? throw new ArgumentNullException(nameof(cliSyntax));
		this.helpOption = helpOption;

		Bind();
	}

	private void Bind()
	{
		int tokenIndex = 0;

		while (tokenIndex < tokens.Count && Error == null && !IsHelpRequested)
			tokenIndex = BindToken(tokenIndex);

		if (Error != null || IsHelpRequested)
			return;

		BindOperands();
		CheckRepeatedOptions();

		UnknownArguments = unknownArguments
			.OrderBy(x => x.Index)
			.Select(x => x.Text)
			.ToList();
	}

	private int BindToken(int tokenIndex)
	{
		switch (tokens[tokenIndex])
		{
			case OptionToken optionToken:
				return BindOption(optionToken, tokenIndex);

			case ShortOptionsToken shortOptionsToken:
				return BindShortOptions(shortOptionsToken, tokenIndex);

			default:
				operandTokens.Add(tokens[tokenIndex]);
				return tokenIndex + 1;
		}
	}

	private int BindOption(OptionToken optionToken, int tokenIndex)
	{
		ParameterMetadata parameter = FindOption(optionToken.Name, optionToken.Form);

		if (parameter == null)
		{
			if (optionToken.InlineValue == null && IsHelpOption(optionToken.Name, optionToken.Form))
			{
				IsHelpRequested = true;
				return tokenIndex + 1;
			}

			AddUnknown(optionToken, optionToken.RawText);
			Suggestion ??= OptionNameSuggestion.Find(optionToken.Name, optionToken.Form, parameters, cliSyntax);

			return optionToken.InlineValue == null
				? SkipValueOfUnknownOption(tokenIndex)
				: tokenIndex + 1;
		}

		if (parameter.IsFlag || optionToken.InlineValue != null)
		{
			AddValue(parameter, optionToken.InlineValue);
			return tokenIndex + 1;
		}

		return BindNextTokenAsValue(parameter, tokenIndex);
	}

	private ParameterMetadata FindOption(string name, NameForm form)
	{
		ParameterMetadata parameter = null;

		if (form != NameForm.Short)
			parameter = parameters.FirstOrDefault(x => x.Name != null && cliSyntax.NameComparer.Equals(x.Name, name));

		if (parameter == null && form != NameForm.Long)
			parameter = FindShortOption(name);

		return parameter;
	}

	private ParameterMetadata FindShortOption(string name)
	{
		return parameters.FirstOrDefault(x => x.ShortName != 0 && cliSyntax.NameComparer.Equals(x.ShortName.ToString(), name));
	}

	/// <summary>
	/// The help option is a flag: given with an inline value, as in <c>--help=x</c>, it is an unknown option.
	/// </summary>
	private bool IsHelpOption(string name, NameForm form)
	{
		return helpOption != null && helpOption.IsNamedAs(name, form, cliSyntax.NameComparer);
	}

	private void AddUnknown(CommandLineToken token, string text)
	{
		unknownArguments.Add((token.Index, text));
	}

	/// <summary>
	/// The type of an unknown option is unknown too. The word after it is taken as its value, and is an unknown
	/// argument as well, rather than given to an operand it was not meant for.
	/// </summary>
	private int SkipValueOfUnknownOption(int tokenIndex)
	{
		int nextIndex = tokenIndex + 1;

		if (nextIndex < tokens.Count && tokens[nextIndex] is WordToken wordToken)
		{
			AddUnknown(wordToken, wordToken.RawText);
			return nextIndex + 1;
		}

		return nextIndex;
	}

	private void AddValue(ParameterMetadata parameter, string value)
	{
		if (!Values.TryGetValue(parameter, out List<string> values))
		{
			values = new List<string>();
			Values.Add(parameter, values);
		}

		values.Add(value);
	}

	/// <summary>
	/// The next token is the value, whatever it looks like, like <c>-5</c> or <c>/home/me</c>, unless the syntax
	/// forced it to be an operand, as <c>--</c> does.
	/// </summary>
	private int BindNextTokenAsValue(ParameterMetadata parameter, int tokenIndex)
	{
		int valueIndex = tokenIndex + 1;
		bool hasValue = valueIndex < tokens.Count && tokens[valueIndex] is not LiteralToken;

		if (!hasValue)
		{
			string optionName = cliSyntax.FormatParameterName(parameter);
			Error = new OptionValueMissingException(commandName, optionName);
			return tokens.Count;
		}

		AddValue(parameter, tokens[valueIndex].RawText);
		return valueIndex + 1;
	}

	private int BindShortOptions(ShortOptionsToken shortOptionsToken, int tokenIndex)
	{
		string letters = shortOptionsToken.Letters;

		for (int letterIndex = 0; letterIndex < letters.Length; letterIndex++)
		{
			char letter = letters[letterIndex];
			bool isLast = letterIndex == letters.Length - 1;
			ParameterMetadata parameter = FindShortOption(letter.ToString());

			if (parameter == null)
			{
				bool hasInlineValue = isLast && shortOptionsToken.InlineValue != null;

				if (!hasInlineValue && IsHelpOption(letter.ToString(), NameForm.Short))
				{
					IsHelpRequested = true;
					return tokenIndex + 1;
				}

				AddUnknown(shortOptionsToken, cliSyntax.FormatShortName(letter) ?? letter.ToString());

				if (isLast && shortOptionsToken.InlineValue == null)
					return SkipValueOfUnknownOption(tokenIndex);

				continue;
			}

			if (parameter.IsFlag)
			{
				AddValue(parameter, isLast ? shortOptionsToken.InlineValue : null);
				continue;
			}

			if (!isLast)
			{
				AddValue(parameter, shortOptionsToken.GetTextAfter(letterIndex));
				return tokenIndex + 1;
			}

			if (shortOptionsToken.InlineValue != null)
			{
				AddValue(parameter, shortOptionsToken.InlineValue);
				return tokenIndex + 1;
			}

			return BindNextTokenAsValue(parameter, tokenIndex);
		}

		return tokenIndex + 1;
	}

	/// <summary>
	/// An anonymous parameter takes the operand at its 1-based <see cref="ParameterMetadata.Order"/>, counted over
	/// all the operands, so a used operand keeps its position.
	/// </summary>
	private void BindOperands()
	{
		HashSet<int> usedPositions = new();

		foreach (ParameterMetadata parameter in parameters.Where(x => x.Order != null))
		{
			int position = parameter.Order.Value - 1;

			if (position < 0 || position >= operandTokens.Count || !usedPositions.Add(position))
				continue;

			AddValue(parameter, operandTokens[position].RawText);
		}

		for (int position = 0; position < operandTokens.Count; position++)
		{
			if (!usedPositions.Contains(position))
				AddUnknown(operandTokens[position], operandTokens[position].RawText);
		}
	}

	/// <summary>
	/// A list adds the values of all its occurrences. Any other parameter accepts several occurrences only when they
	/// all have the same value, as <c>-vvv</c> does for a flag.
	/// </summary>
	private void CheckRepeatedOptions()
	{
		foreach ((ParameterMetadata parameter, List<string> values) in Values)
		{
			if (values.Count < 2 || parameter.IsList)
				continue;

			bool hasSingleValue = values.Distinct().Count() == 1;

			if (!hasSingleValue)
			{
				string optionName = cliSyntax.FormatParameterName(parameter);
				Error = new OptionRepeatedException(commandName, optionName);
				return;
			}

			values.RemoveRange(1, values.Count - 1);
		}
	}
}