using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PyroNetApi
{
    public Task<ITLObject> InvokeWithMessagesRangeAsync(IMessageRange range, ITLObject query, CancellationToken ct = default)
    {
        var req = new InvokeWithMessagesRangeFunc
        {
            Range = range,
            Query = query,
        };
        return _client.CallAsync(req, ct);
    }
}
