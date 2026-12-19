using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesEmojiGroups> GetEmojiProfilePhotoGroupsAsync(int hash, CancellationToken ct = default)
    {
        var req = new MessagesGetEmojiProfilePhotoGroupsFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
