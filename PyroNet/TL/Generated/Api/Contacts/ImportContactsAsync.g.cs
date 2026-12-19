using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<IContactsImportedContacts> ImportContactsAsync(List<IInputContact> contacts, CancellationToken ct = default)
    {
        var req = new ContactsImportContactsFunc
        {
            Contacts = contacts,
        };
        return _client.CallAsync(req, ct);
    }
}
