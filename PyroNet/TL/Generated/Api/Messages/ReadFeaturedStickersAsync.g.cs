using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> ReadFeaturedStickersAsync(List<long> id, CancellationToken ct = default)
    {
        var req = new MessagesReadFeaturedStickersFunc
        {
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
