using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IUpdates> ConfirmSimBindOutboundAsync(string token, CancellationToken ct = default)
    {
        var req = new AccountConfirmSimBindOutboundFunc
        {
            Token = token,
        };
        return _client.CallAsync(req, ct);
    }
}
