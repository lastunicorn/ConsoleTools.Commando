namespace DustInTheWind.ConsoleTools.Commando.Tests.Running;

// Environment.ExitCode, Console.Out, Console.Error and the console colors belong to the whole process, so the tests that
// set them must not run in parallel.
[CollectionDefinition(nameof(ProcessStateCollection))]
public class ProcessStateCollection
{
}