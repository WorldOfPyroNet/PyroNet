using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> GetPaidReactionPrivacyAsync(CancellationToken ct = default)
    {
        var req = new MessagesGetPaidReactionPrivacyFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
