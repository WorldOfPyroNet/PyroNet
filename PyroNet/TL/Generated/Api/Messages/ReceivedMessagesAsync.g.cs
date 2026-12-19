using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<List<IReceivedNotifyMessage>> ReceivedMessagesAsync(int maxId, CancellationToken ct = default)
    {
        var req = new MessagesReceivedMessagesFunc
        {
            MaxId = maxId,
        };
        return _client.CallAsync(req, ct);
    }
}
