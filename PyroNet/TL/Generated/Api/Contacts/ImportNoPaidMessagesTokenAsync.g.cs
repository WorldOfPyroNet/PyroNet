using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<IUser> ImportNoPaidMessagesTokenAsync(IInputUser userId, string token, CancellationToken ct = default)
    {
        var req = new ContactsImportNoPaidMessagesTokenFunc
        {
            UserId = userId,
            Token = token,
        };
        return _client.CallAsync(req, ct);
    }
}
