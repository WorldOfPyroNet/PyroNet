using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<IUpdates> AcceptContactAsync(IInputUser id, CancellationToken ct = default)
    {
        var req = new ContactsAcceptContactFunc
        {
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
