using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<IUser> ImportContactTokenAsync(string token, CancellationToken ct = default)
    {
        var req = new ContactsImportContactTokenFunc
        {
            Token = token,
        };
        return _client.CallAsync(req, ct);
    }
}
