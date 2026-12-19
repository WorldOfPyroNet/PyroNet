using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesWidgetPublicData> GetWidgetPublicDataAsync(IInputPeer peer, int msgId, long hash, CancellationToken ct = default)
    {
        var req = new MessagesGetWidgetPublicDataFunc
        {
            Peer = peer,
            MsgId = msgId,
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
