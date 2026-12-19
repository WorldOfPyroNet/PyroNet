using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<IUpdates> DeleteContactsAsync(List<IInputUser> id, CancellationToken ct = default)
    {
        var req = new ContactsDeleteContactsFunc
        {
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
