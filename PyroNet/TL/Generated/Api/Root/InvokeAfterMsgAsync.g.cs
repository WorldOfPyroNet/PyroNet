using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PyroNetApi
{
    public Task<ITLObject> InvokeAfterMsgAsync(long msgId, ITLObject query, CancellationToken ct = default)
    {
        var req = new InvokeAfterMsgFunc
        {
            MsgId = msgId,
            Query = query,
        };
        return _client.CallAsync(req, ct);
    }
}
