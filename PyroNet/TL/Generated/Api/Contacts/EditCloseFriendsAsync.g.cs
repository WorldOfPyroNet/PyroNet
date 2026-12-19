using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<bool> EditCloseFriendsAsync(List<long> id, CancellationToken ct = default)
    {
        var req = new ContactsEditCloseFriendsFunc
        {
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
