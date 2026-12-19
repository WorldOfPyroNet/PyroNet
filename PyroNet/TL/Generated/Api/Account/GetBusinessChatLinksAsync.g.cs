using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountBusinessChatLinks> GetBusinessChatLinksAsync(CancellationToken ct = default)
    {
        var req = new AccountGetBusinessChatLinksFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
