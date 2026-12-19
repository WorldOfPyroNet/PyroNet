using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AicomposeApi
{
    public Task<IAicomposeTones> GetTonesAsync(long hash, CancellationToken ct = default)
    {
        var req = new AicomposeGetTonesFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
