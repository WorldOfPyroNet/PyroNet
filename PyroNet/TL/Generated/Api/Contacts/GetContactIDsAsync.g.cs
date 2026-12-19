using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<List<int>> GetContactIDsAsync(long hash, CancellationToken ct = default)
    {
        var req = new ContactsGetContactIDsFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
