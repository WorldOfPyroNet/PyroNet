using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountSavedMusicIds> GetSavedMusicIdsAsync(long hash, CancellationToken ct = default)
    {
        var req = new AccountGetSavedMusicIdsFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
