using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> SaveMusicAsync(IInputDocument id, bool unsave = false, IInputDocument? afterId = null, CancellationToken ct = default)
    {
        var req = new AccountSaveMusicFunc
        {
            Id = id,
            Unsave = unsave,
            AfterId = afterId,
        };
        return _client.CallAsync(req, ct);
    }
}
