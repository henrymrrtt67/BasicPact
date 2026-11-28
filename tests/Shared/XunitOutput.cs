using PactNet.Infrastructure.Outputters;
using Xunit;

namespace PactTests.Shared;

/// <summary>Routes PactNet log output to the xUnit test output window.</summary>
internal sealed class XunitOutput(ITestOutputHelper output) : IOutput
{
    public void WriteLine(string line) => output.WriteLine(line);
}
