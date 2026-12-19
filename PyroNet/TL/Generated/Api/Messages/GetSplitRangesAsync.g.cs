using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<List<IMessageRange>> GetSplitRangesAsync(CancellationToken ct = default)
    {
        var req = new MessagesGetSplitRangesFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
