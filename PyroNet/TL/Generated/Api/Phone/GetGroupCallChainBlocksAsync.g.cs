using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IUpdates> GetGroupCallChainBlocksAsync(IInputGroupCall call, int subChainId, int offset, int limit, CancellationToken ct = default)
    {
        var req = new PhoneGetGroupCallChainBlocksFunc
        {
            Call = call,
            SubChainId = subChainId,
            Offset = offset,
            Limit = limit,
        };
        return _client.CallAsync(req, ct);
    }
}
