using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> SendInlineBotResultAsync(IInputPeer peer, long randomId, long queryId, string id, bool silent = false, bool background = false, bool clearDraft = false, bool hideVia = false, IInputReplyTo? replyTo = null, int? scheduleDate = null, IInputPeer? sendAs = null, IInputQuickReplyShortcut? quickReplyShortcut = null, long? allowPaidStars = null, CancellationToken ct = default)
    {
        var req = new MessagesSendInlineBotResultFunc
        {
            Peer = peer,
            RandomId = randomId,
            QueryId = queryId,
            Id = id,
            Silent = silent,
            Background = background,
            ClearDraft = clearDraft,
            HideVia = hideVia,
            ReplyTo = replyTo,
            ScheduleDate = scheduleDate,
            SendAs = sendAs,
            QuickReplyShortcut = quickReplyShortcut,
            AllowPaidStars = allowPaidStars,
        };
        return _client.CallAsync(req, ct);
    }
}
