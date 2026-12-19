using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<bool> ResetTopPeerRatingAsync(ITopPeerCategory category, IInputPeer peer, CancellationToken ct = default)
    {
        var req = new ContactsResetTopPeerRatingFunc
        {
            Category = category,
            Peer = peer,
        };
        return _client.CallAsync(req, ct);
    }
}
