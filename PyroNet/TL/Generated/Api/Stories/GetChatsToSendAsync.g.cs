using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StoriesApi
{
    public Task<IMessagesChats> GetChatsToSendAsync(CancellationToken ct = default)
    {
        var req = new StoriesGetChatsToSendFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
