using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesEmojiGroups> GetEmojiStatusGroupsAsync(int hash, CancellationToken ct = default)
    {
        var req = new MessagesGetEmojiStatusGroupsFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
