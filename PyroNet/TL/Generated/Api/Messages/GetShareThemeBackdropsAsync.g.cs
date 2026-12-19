using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IShareThemeBackdrops> GetShareThemeBackdropsAsync(int hash, CancellationToken ct = default)
    {
        var req = new MessagesGetShareThemeBackdropsFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
