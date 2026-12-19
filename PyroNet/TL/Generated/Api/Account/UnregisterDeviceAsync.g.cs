using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> UnregisterDeviceAsync(int tokenType, string token, List<long> otherUids, CancellationToken ct = default)
    {
        var req = new AccountUnregisterDeviceFunc
        {
            TokenType = tokenType,
            Token = token,
            OtherUids = otherUids,
        };
        return _client.CallAsync(req, ct);
    }
}
