using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesBotWidgetQueryAnswer> GetBotWidgetQueryAnswerAsync(IInputPeer peer, int msgId, IWidgetQueryType queryType, byte[] data, CancellationToken ct = default)
    {
        var req = new MessagesGetBotWidgetQueryAnswerFunc
        {
            Peer = peer,
            MsgId = msgId,
            QueryType = queryType,
            Data = data,
        };
        return _client.CallAsync(req, ct);
    }
}
