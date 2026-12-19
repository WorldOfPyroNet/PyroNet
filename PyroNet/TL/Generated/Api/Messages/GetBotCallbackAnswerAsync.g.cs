using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesBotCallbackAnswer> GetBotCallbackAnswerAsync(IInputPeer peer, int msgId, bool game = false, byte[]? data = null, IInputCheckPasswordSRP? password = null, CancellationToken ct = default)
    {
        var req = new MessagesGetBotCallbackAnswerFunc
        {
            Peer = peer,
            MsgId = msgId,
            Game = game,
            Data = data,
            Password = password,
        };
        return _client.CallAsync(req, ct);
    }
}
