using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountEmojiStatuses> GetDefaultEmojiStatusesAsync(long hash, CancellationToken ct = default)
    {
        var req = new AccountGetDefaultEmojiStatusesFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
