using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesAvailableEffects> GetAvailableEffectsAsync(int hash, CancellationToken ct = default)
    {
        var req = new MessagesGetAvailableEffectsFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
