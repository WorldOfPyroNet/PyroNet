using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<IExportedNoPaidMessagesToken> ExportNoPaidMessagesTokenAsync(bool revoke = false, bool temporary = false, CancellationToken ct = default)
    {
        var req = new ContactsExportNoPaidMessagesTokenFunc
        {
            Revoke = revoke,
            Temporary = temporary,
        };
        return _client.CallAsync(req, ct);
    }
}
