using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AuthApi
{
    public Task<bool> DropTempAuthKeysAsync(List<long> exceptAuthKeys, CancellationToken ct = default)
    {
        var req = new AuthDropTempAuthKeysFunc
        {
            ExceptAuthKeys = exceptAuthKeys,
        };
        return _client.CallAsync(req, ct);
    }
}
