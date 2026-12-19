using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> EditMessageWidgetDataAsync(IInputPeer peer, int id, string? publicData = null, string? chatData = null, CancellationToken ct = default)
    {
        var req = new MessagesEditMessageWidgetDataFunc
        {
            Peer = peer,
            Id = id,
            PublicData = publicData,
            ChatData = chatData,
        };
        return _client.CallAsync(req, ct);
    }
}
