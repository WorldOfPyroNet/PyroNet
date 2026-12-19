using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountEmojiStatuses> GetChannelDefaultEmojiStatusesAsync(long hash, CancellationToken ct = default)
    {
        var req = new AccountGetChannelDefaultEmojiStatusesFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
