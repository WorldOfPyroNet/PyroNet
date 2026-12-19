using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<bool> ResetSavedAsync(CancellationToken ct = default)
    {
        var req = new ContactsResetSavedFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
