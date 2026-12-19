using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesPreparedInlineMessage> GetPreparedInlineMessageAsync(IInputUser bot, string id, CancellationToken ct = default)
    {
        var req = new MessagesGetPreparedInlineMessageFunc
        {
            Bot = bot,
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
