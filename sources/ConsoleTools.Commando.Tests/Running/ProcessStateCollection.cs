namespace DustInTheWind.ConsoleTools.Commando.Tests.Running;

// Environment.ExitCode and Console.Error belong to the whole process, so the tests that set them must not run in parallel.
[CollectionDefinition(nameof(ProcessStateCollection))]
public class ProcessStateCollection
{
}