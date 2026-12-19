using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<bool> DisplayStarGiftAsync(string slug, IInputPeer? peer = null, CancellationToken ct = default)
    {
        var req = new PaymentsDisplayStarGiftFunc
        {
            Slug = slug,
            Peer = peer,
        };
        return _client.CallAsync(req, ct);
    }
}
