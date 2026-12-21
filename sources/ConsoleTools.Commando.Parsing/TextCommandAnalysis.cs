using DustInTheWind.ConsoleTools.Commando.Syntax;

namespace DustInTheWind.ConsoleTools.Commando.Parsing;

internal class TextCommandAnalysis
{
    private readonly string[] args;

    public TextCommandAnalysis(string[] args)
    {
        this.args = args ?? throw new ArgumentNullException(nameof(args));
    }

    public XCommand Analyze()
    {
        XCommand xCommand = new()
        {
            UnderlyingArgs = args
        };

        IEnumerable<Argument> arguments = EnumerateArguments();
        bool isFirst = true;

        foreach (Argument argument in arguments)
        {
            bool isCommandName = isFirst && argument.IsAnonymousArgument && !argument.IsForcedToBeAnonymous;
            isFirst = false;

            if (isCommandName)
            {
                xCommand.Name = argument.Value;
                continue;
            }

            XArgument xArgument = new(argument.Name, argument.Value);
            xCommand.AddParameter(xArgument);
        }

        return xCommand;
    }

    private IEnumerable<Argument> EnumerateArguments()
    {
        using ArgumentEnumerator argumentEnumerator = new(args);

        while (argumentEnumerator.MoveNext())
            yield return argumentEnumerator.Current;
    }
}