using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> CreateForumTopicAsync(IInputPeer peer, string title, long randomId, bool titleMissing = false, int? iconColor = null, long? iconEmojiId = null, IInputPeer? sendAs = null, CancellationToken ct = default)
    {
        var req = new MessagesCreateForumTopicFunc
        {
            Peer = peer,
            Title = title,
            RandomId = randomId,
            TitleMissing = titleMissing,
            IconColor = iconColor,
            IconEmojiId = iconEmojiId,
            SendAs = sendAs,
        };
        return _client.CallAsync(req, ct);
    }
}
