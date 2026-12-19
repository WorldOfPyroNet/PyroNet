using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountPrivacyRules> SetPrivacyAsync(IInputPrivacyKey key, List<IInputPrivacyRule> rules, CancellationToken ct = default)
    {
        var req = new AccountSetPrivacyFunc
        {
            Key = key,
            Rules = rules,
        };
        return _client.CallAsync(req, ct);
    }
}
