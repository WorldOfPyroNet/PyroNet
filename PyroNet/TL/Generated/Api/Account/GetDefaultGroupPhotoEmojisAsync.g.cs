using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IEmojiList> GetDefaultGroupPhotoEmojisAsync(long hash, CancellationToken ct = default)
    {
        var req = new AccountGetDefaultGroupPhotoEmojisFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
