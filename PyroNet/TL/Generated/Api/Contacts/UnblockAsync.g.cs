using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<bool> UnblockAsync(IInputPeer id, bool myStoriesFrom = false, CancellationToken ct = default)
    {
        var req = new ContactsUnblockFunc
        {
            Id = id,
            MyStoriesFrom = myStoriesFrom,
        };
        return _client.CallAsync(req, ct);
    }
}
