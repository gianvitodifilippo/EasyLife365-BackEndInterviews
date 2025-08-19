using System.Collections.Concurrent;

namespace Interviews.Lib;

using MyKey = (string AppId, string TenantId);

public sealed class SomeObjectProvider
{
    private readonly ConcurrentDictionary<MyKey, SomeObject> _myObjects = [];

    public SomeObject GetMyObject(string appId, string tenantId)
    {
        MyKey key = (appId, tenantId);
        return _myObjects.GetOrAdd(key, CreateMyObject);
    }

    private static SomeObject CreateMyObject(MyKey key)
    {
        // Slow and/or memory-intense factory function
        #region Implementation
        throw new NotImplementedException();
        #endregion
    }
}
