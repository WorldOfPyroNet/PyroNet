using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<IExportedContactToken> ExportContactTokenAsync(CancellationToken ct = default)
    {
        var req = new ContactsExportContactTokenFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
