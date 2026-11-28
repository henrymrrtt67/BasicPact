namespace PactTests.Shared;

internal static class PactPaths
{
    public const string ConsumerName = "Consumer";
    public const string ProviderName = "BasicApi";

    /// <summary>The repository-level <c>pacts/</c> folder, shared by consumer and provider tests.</summary>
    public static string PactDirectory { get; } = Path.Combine(FindRepositoryRoot(), "pacts");

    public static string PactFile { get; } = Path.Combine(PactDirectory, $"{ConsumerName}-{ProviderName}.json");

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "BasicPact.slnx")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName
            ?? throw new InvalidOperationException("Could not locate the repository root (BasicPact.slnx).");
    }
}
