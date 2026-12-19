using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesAffectedMessages> ReadMessageContentsAsync(List<int> id, CancellationToken ct = default)
    {
        var req = new MessagesReadMessageContentsFunc
        {
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
