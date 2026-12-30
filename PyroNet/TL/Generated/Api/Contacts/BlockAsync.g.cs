using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<bool> BlockAsync(IInputPeer id, bool myStoriesFrom = false, int? untilDate = null, CancellationToken ct = default)
    {
        var req = new ContactsBlockFunc
        {
            Id = id,
            MyStoriesFrom = myStoriesFrom,
            UntilDate = untilDate,
        };
        return _client.CallAsync(req, ct);
    }
}
