using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> SaveDraftAsync(IInputPeer peer, string message, bool noWebpage = false, bool invertMedia = false, IInputReplyTo? replyTo = null, List<IMessageEntity>? entities = null, IInputMedia? media = null, long? effect = null, ISuggestedPost? suggestedPost = null, IInputRichMessage? richMessage = null, CancellationToken ct = default)
    {
        var req = new MessagesSaveDraftFunc
        {
            Peer = peer,
            Message = message,
            NoWebpage = noWebpage,
            InvertMedia = invertMedia,
            ReplyTo = replyTo,
            Entities = entities,
            Media = media,
            Effect = effect,
            SuggestedPost = suggestedPost,
            RichMessage = richMessage,
        };
        return _client.CallAsync(req, ct);
    }
}
