using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class FeedApi
{
    public Task<IMessagesSponsoredMessages> GetSponsoredMessagesAsync(bool forYou = false, CancellationToken ct = default)
    {
        var req = new FeedGetSponsoredMessagesFunc
        {
            ForYou = forYou,
        };
        return _client.CallAsync(req, ct);
    }
}
