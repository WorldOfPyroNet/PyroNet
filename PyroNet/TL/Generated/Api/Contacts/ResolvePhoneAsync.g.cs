using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<IContactsResolvedPeer> ResolvePhoneAsync(string phone, CancellationToken ct = default)
    {
        var req = new ContactsResolvePhoneFunc
        {
            Phone = phone,
        };
        return _client.CallAsync(req, ct);
    }
}
