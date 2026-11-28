namespace PactTests.Shared;

/// <summary>Provider state names, shared so consumer and provider can't drift apart.</summary>
internal static class ProviderStates
{
    public const string ObjectExists = "an object with id 'tester' exists";
    public const string ObjectDoesNotExist = "no object with id 'missing' exists";
}
