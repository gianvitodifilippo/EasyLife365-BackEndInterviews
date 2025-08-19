using Interviews.Lib;

namespace Interviews.Services;

public class MyService(SomeObjectProvider provider)
{
    public async Task<string> GetSomeStringAsync(string appId, string tenantId, CancellationToken cancellationToken = default)
    {
        SomeObject someObject = provider.GetMyObject(appId, tenantId);

        await DoSomeWorkAsync(cancellationToken);

        return someObject.SomeString;
    }

    private static Task DoSomeWorkAsync(CancellationToken cancellationToken = default)
    {
        #region Implementation
        throw new NotImplementedException();
        #endregion
    }
}
