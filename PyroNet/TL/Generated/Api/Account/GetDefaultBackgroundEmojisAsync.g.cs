using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IEmojiList> GetDefaultBackgroundEmojisAsync(long hash, CancellationToken ct = default)
    {
        var req = new AccountGetDefaultBackgroundEmojisFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
