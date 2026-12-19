using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<IContactsResolvedPeer> ResolveUsernameAsync(string username, string? referer = null, CancellationToken ct = default)
    {
        var req = new ContactsResolveUsernameFunc
        {
            Username = username,
            Referer = referer,
        };
        return _client.CallAsync(req, ct);
    }
}
