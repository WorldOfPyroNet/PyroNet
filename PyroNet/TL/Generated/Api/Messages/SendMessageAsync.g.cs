using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> SendMessageAsync(IInputPeer peer, string message, long randomId, bool noWebpage = false, bool silent = false, bool background = false, bool clearDraft = false, bool noforwards = false, bool updateStickersetsOrder = false, bool invertMedia = false, bool allowPaidFloodskip = false, IInputReplyTo? replyTo = null, IReplyMarkup? replyMarkup = null, List<IMessageEntity>? entities = null, int? scheduleDate = null, int? scheduleRepeatPeriod = null, IInputPeer? sendAs = null, IInputQuickReplyShortcut? quickReplyShortcut = null, long? effect = null, long? allowPaidStars = null, ISuggestedPost? suggestedPost = null, IInputRichMessage? richMessage = null, CancellationToken ct = default)
    {
        var req = new MessagesSendMessageFunc
        {
            Peer = peer,
            Message = message,
            RandomId = randomId,
            NoWebpage = noWebpage,
            Silent = silent,
            Background = background,
            ClearDraft = clearDraft,
            Noforwards = noforwards,
            UpdateStickersetsOrder = updateStickersetsOrder,
            InvertMedia = invertMedia,
            AllowPaidFloodskip = allowPaidFloodskip,
            ReplyTo = replyTo,
            ReplyMarkup = replyMarkup,
            Entities = entities,
            ScheduleDate = scheduleDate,
            ScheduleRepeatPeriod = scheduleRepeatPeriod,
            SendAs = sendAs,
            QuickReplyShortcut = quickReplyShortcut,
            Effect = effect,
            AllowPaidStars = allowPaidStars,
            SuggestedPost = suggestedPost,
            RichMessage = richMessage,
        };
        return _client.CallAsync(req, ct);
    }
}
