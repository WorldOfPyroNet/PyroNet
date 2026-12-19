using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IUpdates> SetCallRatingAsync(IInputPhoneCall peer, int rating, string comment, bool userInitiative = false, CancellationToken ct = default)
    {
        var req = new PhoneSetCallRatingFunc
        {
            Peer = peer,
            Rating = rating,
            Comment = comment,
            UserInitiative = userInitiative,
        };
        return _client.CallAsync(req, ct);
    }
}
