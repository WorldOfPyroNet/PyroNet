using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<List<ISavedContact>> GetSavedAsync(CancellationToken ct = default)
    {
        var req = new ContactsGetSavedFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
