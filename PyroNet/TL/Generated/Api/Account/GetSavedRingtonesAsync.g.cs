using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountSavedRingtones> GetSavedRingtonesAsync(long hash, CancellationToken ct = default)
    {
        var req = new AccountGetSavedRingtonesFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
