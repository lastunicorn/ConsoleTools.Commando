namespace DustInTheWind.ConsoleTools.Commando.Metadata;

public class ObjectFrozenException : Exception
{
    private const string DefaultMessage = "The object was frozen. Any additional changes are not allowed.";

    public ObjectFrozenException()
        : base(DefaultMessage)
    {
    }
}