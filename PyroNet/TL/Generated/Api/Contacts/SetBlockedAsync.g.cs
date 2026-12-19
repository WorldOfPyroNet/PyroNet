using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<bool> SetBlockedAsync(List<IInputPeer> id, int limit, bool myStoriesFrom = false, CancellationToken ct = default)
    {
        var req = new ContactsSetBlockedFunc
        {
            Id = id,
            Limit = limit,
            MyStoriesFrom = myStoriesFrom,
        };
        return _client.CallAsync(req, ct);
    }
}
