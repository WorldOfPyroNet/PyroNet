using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesBotPreparedInlineMessage> SavePreparedInlineMessageAsync(IInputBotInlineResult result, IInputUser userId, List<IInlineQueryPeerType>? peerTypes = null, CancellationToken ct = default)
    {
        var req = new MessagesSavePreparedInlineMessageFunc
        {
            Result = result,
            UserId = userId,
            PeerTypes = peerTypes,
        };
        return _client.CallAsync(req, ct);
    }
}
