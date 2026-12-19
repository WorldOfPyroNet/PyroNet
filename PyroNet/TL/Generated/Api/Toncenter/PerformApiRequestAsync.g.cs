using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ToncenterApi
{
    public Task<IToncenterApiResponse> PerformApiRequestAsync(string endpoint, bool post = false, string? query = null, string? payload = null, CancellationToken ct = default)
    {
        var req = new ToncenterPerformApiRequestFunc
        {
            Endpoint = endpoint,
            Post = post,
            Query = query,
            Payload = payload,
        };
        return _client.CallAsync(req, ct);
    }
}
