using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PyroNetApi
{
    public Task<ITLObject> InvokeAfterMsgsAsync(List<long> msgIds, ITLObject query, CancellationToken ct = default)
    {
        var req = new InvokeAfterMsgsFunc
        {
            MsgIds = msgIds,
            Query = query,
        };
        return _client.CallAsync(req, ct);
    }
}
