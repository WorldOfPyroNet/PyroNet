using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesMessages> SearchSentMediaAsync(string q, IMessagesFilter filter, int limit, CancellationToken ct = default)
    {
        var req = new MessagesSearchSentMediaFunc
        {
            Q = q,
            Filter = filter,
            Limit = limit,
        };
        return _client.CallAsync(req, ct);
    }
}
