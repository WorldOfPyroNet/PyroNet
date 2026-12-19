using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountPrivacyRules> GetPrivacyAsync(IInputPrivacyKey key, CancellationToken ct = default)
    {
        var req = new AccountGetPrivacyFunc
        {
            Key = key,
        };
        return _client.CallAsync(req, ct);
    }
}
