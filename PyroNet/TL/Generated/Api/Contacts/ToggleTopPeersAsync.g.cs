using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<bool> ToggleTopPeersAsync(bool enabled, CancellationToken ct = default)
    {
        var req = new ContactsToggleTopPeersFunc
        {
            Enabled = enabled,
        };
        return _client.CallAsync(req, ct);
    }
}
