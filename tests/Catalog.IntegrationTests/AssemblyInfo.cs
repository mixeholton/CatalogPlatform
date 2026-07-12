using Xunit;

// Integration tests spin up in-process hosts via WebApplicationFactory<Program>.
// Each test class is its own xUnit collection, so by default they build hosts
// concurrently. Concurrent host builds race on the shared
// "Microsoft.Extensions.Hosting" diagnostic listener that WebApplicationFactory
// uses to capture the IHost, which intermittently surfaces as
// "The entry point exited without ever building an IHost".
// Serializing the collections removes that race.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
