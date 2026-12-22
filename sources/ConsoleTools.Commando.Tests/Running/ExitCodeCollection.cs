namespace DustInTheWind.ConsoleTools.Commando.Tests.Running;

// Environment.ExitCode belongs to the whole process, so the tests that set it must not run in parallel.
[CollectionDefinition(nameof(ExitCodeCollection))]
public class ExitCodeCollection
{
}