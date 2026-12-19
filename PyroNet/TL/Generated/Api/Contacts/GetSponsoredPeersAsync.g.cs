using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<IContactsSponsoredPeers> GetSponsoredPeersAsync(string q, CancellationToken ct = default)
    {
        var req = new ContactsGetSponsoredPeersFunc
        {
            Q = q,
        };
        return _client.CallAsync(req, ct);
    }
}
