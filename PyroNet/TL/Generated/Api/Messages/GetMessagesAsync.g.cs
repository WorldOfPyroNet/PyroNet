using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesMessages> GetMessagesAsync(List<IInputMessage> id, CancellationToken ct = default)
    {
        var req = new MessagesGetMessagesFunc
        {
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
