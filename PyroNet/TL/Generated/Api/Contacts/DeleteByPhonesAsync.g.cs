using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<bool> DeleteByPhonesAsync(List<string> phones, CancellationToken ct = default)
    {
        var req = new ContactsDeleteByPhonesFunc
        {
            Phones = phones,
        };
        return _client.CallAsync(req, ct);
    }
}
