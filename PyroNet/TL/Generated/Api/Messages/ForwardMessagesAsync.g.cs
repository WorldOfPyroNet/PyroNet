using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> ForwardMessagesAsync(IInputPeer fromPeer, List<int> id, List<long> randomId, IInputPeer toPeer, bool silent = false, bool background = false, bool withMyScore = false, bool dropAuthor = false, bool dropMediaCaptions = false, bool noforwards = false, bool allowPaidFloodskip = false, bool fromEphemeral = false, int? topMsgId = null, IInputReplyTo? replyTo = null, int? scheduleDate = null, int? scheduleRepeatPeriod = null, IInputPeer? sendAs = null, IInputQuickReplyShortcut? quickReplyShortcut = null, long? effect = null, int? videoTimestamp = null, long? allowPaidStars = null, ISuggestedPost? suggestedPost = null, CancellationToken ct = default)
    {
        var req = new MessagesForwardMessagesFunc
        {
            FromPeer = fromPeer,
            Id = id,
            RandomId = randomId,
            ToPeer = toPeer,
            Silent = silent,
            Background = background,
            WithMyScore = withMyScore,
            DropAuthor = dropAuthor,
            DropMediaCaptions = dropMediaCaptions,
            Noforwards = noforwards,
            AllowPaidFloodskip = allowPaidFloodskip,
            FromEphemeral = fromEphemeral,
            TopMsgId = topMsgId,
            ReplyTo = replyTo,
            ScheduleDate = scheduleDate,
            ScheduleRepeatPeriod = scheduleRepeatPeriod,
            SendAs = sendAs,
            QuickReplyShortcut = quickReplyShortcut,
            Effect = effect,
            VideoTimestamp = videoTimestamp,
            AllowPaidStars = allowPaidStars,
            SuggestedPost = suggestedPost,
        };
        return _client.CallAsync(req, ct);
    }
}
