using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IAttachMenuBots> GetAttachMenuBotsAsync(long hash, CancellationToken ct = default)
    {
        var req = new MessagesGetAttachMenuBotsFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
