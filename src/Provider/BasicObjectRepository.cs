using System.Collections.Concurrent;

namespace Provider;

public interface IBasicObjectRepository
{
    BasicObject? Get(string id);
    void Upsert(BasicObject basicObject);
    void Delete(string id);
}

/// <summary>Simple thread-safe in-memory store, standing in for a real database.</summary>
public sealed class InMemoryBasicObjectRepository : IBasicObjectRepository
{
    private readonly ConcurrentDictionary<string, BasicObject> _store = new(StringComparer.OrdinalIgnoreCase);

    public BasicObject? Get(string id) => _store.GetValueOrDefault(id);

    public void Upsert(BasicObject basicObject) => _store[basicObject.Id] = basicObject;

    public void Delete(string id) => _store.TryRemove(id, out _);
}
