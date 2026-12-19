using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountSimBindChallenge> RequestSimBindOutboundAsync(CancellationToken ct = default)
    {
        var req = new AccountRequestSimBindOutboundFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
