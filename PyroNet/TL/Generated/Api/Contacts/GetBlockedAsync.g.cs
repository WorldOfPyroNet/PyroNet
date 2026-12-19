using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<IContactsBlocked> GetBlockedAsync(int offset, int limit, bool myStoriesFrom = false, CancellationToken ct = default)
    {
        var req = new ContactsGetBlockedFunc
        {
            Offset = offset,
            Limit = limit,
            MyStoriesFrom = myStoriesFrom,
        };
        return _client.CallAsync(req, ct);
    }
}
