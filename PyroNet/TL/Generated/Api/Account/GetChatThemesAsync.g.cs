using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountThemes> GetChatThemesAsync(long hash, CancellationToken ct = default)
    {
        var req = new AccountGetChatThemesFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
