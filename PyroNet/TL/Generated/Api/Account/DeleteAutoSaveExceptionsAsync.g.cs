using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> DeleteAutoSaveExceptionsAsync(CancellationToken ct = default)
    {
        var req = new AccountDeleteAutoSaveExceptionsFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
