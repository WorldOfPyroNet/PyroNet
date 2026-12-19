using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<IContactsContactBirthdays> GetBirthdaysAsync(CancellationToken ct = default)
    {
        var req = new ContactsGetBirthdaysFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
