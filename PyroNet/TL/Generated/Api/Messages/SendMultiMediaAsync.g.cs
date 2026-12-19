using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> SendMultiMediaAsync(IInputPeer peer, List<IInputSingleMedia> multiMedia, bool silent = false, bool background = false, bool clearDraft = false, bool noforwards = false, bool updateStickersetsOrder = false, bool invertMedia = false, bool allowPaidFloodskip = false, IInputReplyTo? replyTo = null, int? scheduleDate = null, IInputPeer? sendAs = null, IInputQuickReplyShortcut? quickReplyShortcut = null, long? effect = null, long? allowPaidStars = null, CancellationToken ct = default)
    {
        var req = new MessagesSendMultiMediaFunc
        {
            Peer = peer,
            MultiMedia = multiMedia,
            Silent = silent,
            Background = background,
            ClearDraft = clearDraft,
            Noforwards = noforwards,
            UpdateStickersetsOrder = updateStickersetsOrder,
            InvertMedia = invertMedia,
            AllowPaidFloodskip = allowPaidFloodskip,
            ReplyTo = replyTo,
            ScheduleDate = scheduleDate,
            SendAs = sendAs,
            QuickReplyShortcut = quickReplyShortcut,
            Effect = effect,
            AllowPaidStars = allowPaidStars,
        };
        return _client.CallAsync(req, ct);
    }
}
