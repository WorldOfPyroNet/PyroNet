using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<List<IContactStatus>> GetStatusesAsync(CancellationToken ct = default)
    {
        var req = new ContactsGetStatusesFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
