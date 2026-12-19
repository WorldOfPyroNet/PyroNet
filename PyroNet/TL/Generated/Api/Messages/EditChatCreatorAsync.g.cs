using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> EditChatCreatorAsync(IInputPeer peer, IInputUser userId, IInputCheckPasswordSRP password, CancellationToken ct = default)
    {
        var req = new MessagesEditChatCreatorFunc
        {
            Peer = peer,
            UserId = userId,
            Password = password,
        };
        return _client.CallAsync(req, ct);
    }
}
