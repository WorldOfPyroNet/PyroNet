using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountEmojiStatuses> GetRecentEmojiStatusesAsync(long hash, CancellationToken ct = default)
    {
        var req = new AccountGetRecentEmojiStatusesFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
