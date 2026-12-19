using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class HelpApi
{
    public Task<bool> DismissSuggestionAsync(IInputPeer peer, string suggestion, CancellationToken ct = default)
    {
        var req = new HelpDismissSuggestionFunc
        {
            Peer = peer,
            Suggestion = suggestion,
        };
        return _client.CallAsync(req, ct);
    }
}
