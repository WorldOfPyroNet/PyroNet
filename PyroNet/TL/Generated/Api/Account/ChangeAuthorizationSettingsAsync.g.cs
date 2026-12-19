using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> ChangeAuthorizationSettingsAsync(long hash, bool confirmed = false, bool? encryptedRequestsDisabled = null, bool? callRequestsDisabled = null, CancellationToken ct = default)
    {
        var req = new AccountChangeAuthorizationSettingsFunc
        {
            Hash = hash,
            Confirmed = confirmed,
            EncryptedRequestsDisabled = encryptedRequestsDisabled,
            CallRequestsDisabled = callRequestsDisabled,
        };
        return _client.CallAsync(req, ct);
    }
}
