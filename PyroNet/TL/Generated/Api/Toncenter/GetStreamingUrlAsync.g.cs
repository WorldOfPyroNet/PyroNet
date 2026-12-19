using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ToncenterApi
{
    public Task<IToncenterStreamingUrl> GetStreamingUrlAsync(CancellationToken ct = default)
    {
        var req = new ToncenterGetStreamingUrlFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
