using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> EditChatAboutAsync(IInputPeer peer, string about, CancellationToken ct = default)
    {
        var req = new MessagesEditChatAboutFunc
        {
            Peer = peer,
            About = about,
        };
        return _client.CallAsync(req, ct);
    }
}
