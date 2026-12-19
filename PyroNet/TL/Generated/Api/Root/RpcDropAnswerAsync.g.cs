using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PyroNetApi
{
    public Task<IRpcDropAnswer> RpcDropAnswerAsync(long reqMsgId, CancellationToken ct = default)
    {
        var req = new RpcDropAnswerFunc
        {
            ReqMsgId = reqMsgId,
        };
        return _client.CallAsync(req, ct);
    }
}
