using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> SetEncryptedTypingAsync(IInputEncryptedChat peer, bool typing, CancellationToken ct = default)
    {
        var req = new MessagesSetEncryptedTypingFunc
        {
            Peer = peer,
            Typing = typing,
        };
        return _client.CallAsync(req, ct);
    }
}
