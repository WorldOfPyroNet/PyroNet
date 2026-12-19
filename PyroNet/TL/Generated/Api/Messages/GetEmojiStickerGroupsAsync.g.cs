using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesEmojiGroups> GetEmojiStickerGroupsAsync(int hash, CancellationToken ct = default)
    {
        var req = new MessagesGetEmojiStickerGroupsFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
