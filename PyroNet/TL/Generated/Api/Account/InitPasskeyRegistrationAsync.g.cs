using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountPasskeyRegistrationOptions> InitPasskeyRegistrationAsync(CancellationToken ct = default)
    {
        var req = new AccountInitPasskeyRegistrationFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
