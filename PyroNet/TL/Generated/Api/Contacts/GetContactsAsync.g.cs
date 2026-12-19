using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<IContactsContacts> GetContactsAsync(long hash, CancellationToken ct = default)
    {
        var req = new ContactsGetContactsFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
