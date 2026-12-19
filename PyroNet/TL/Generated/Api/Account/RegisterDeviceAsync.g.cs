using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> RegisterDeviceAsync(int tokenType, string token, bool appSandbox, byte[] secret, List<long> otherUids, bool noMuted = false, CancellationToken ct = default)
    {
        var req = new AccountRegisterDeviceFunc
        {
            TokenType = tokenType,
            Token = token,
            AppSandbox = appSandbox,
            Secret = secret,
            OtherUids = otherUids,
            NoMuted = noMuted,
        };
        return _client.CallAsync(req, ct);
    }
}
