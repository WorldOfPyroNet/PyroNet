using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> ClearRecentEmojiStatusesAsync(CancellationToken ct = default)
    {
        var req = new AccountClearRecentEmojiStatusesFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
