using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<bool> UpdateContactNoteAsync(IInputUser id, ITextWithEntities note, CancellationToken ct = default)
    {
        var req = new ContactsUpdateContactNoteFunc
        {
            Id = id,
            Note = note,
        };
        return _client.CallAsync(req, ct);
    }
}
