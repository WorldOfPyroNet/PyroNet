using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<IContactsFound> SearchAsync(string q, int limit, bool broadcasts = false, bool bots = false, CancellationToken ct = default)
    {
        var req = new ContactsSearchFunc
        {
            Q = q,
            Limit = limit,
            Broadcasts = broadcasts,
            Bots = bots,
        };
        return _client.CallAsync(req, ct);
    }
}
