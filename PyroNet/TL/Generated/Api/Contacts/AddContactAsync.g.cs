using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<IUpdates> AddContactAsync(IInputUser id, string firstName, string lastName, string phone, bool addPhonePrivacyException = false, ITextWithEntities? note = null, CancellationToken ct = default)
    {
        var req = new ContactsAddContactFunc
        {
            Id = id,
            FirstName = firstName,
            LastName = lastName,
            Phone = phone,
            AddPhonePrivacyException = addPhonePrivacyException,
            Note = note,
        };
        return _client.CallAsync(req, ct);
    }
}
