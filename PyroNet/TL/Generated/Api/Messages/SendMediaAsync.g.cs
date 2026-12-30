using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> SendMediaAsync(IInputPeer peer, IInputMedia media, string message, long randomId, bool silent = false, bool background = false, bool clearDraft = false, bool noforwards = false, bool updateStickersetsOrder = false, bool invertMedia = false, bool allowPaidFloodskip = false, bool transcribed = false, IInputReplyTo? replyTo = null, List<ITranscriptionTimestamp>? transcriptionTimestamps = null, IReplyMarkup? replyMarkup = null, List<IMessageEntity>? entities = null, int? scheduleDate = null, int? scheduleRepeatPeriod = null, IInputPeer? sendAs = null, IInputQuickReplyShortcut? quickReplyShortcut = null, long? effect = null, long? allowPaidStars = null, ISuggestedPost? suggestedPost = null, CancellationToken ct = default)
    {
        var req = new MessagesSendMediaFunc
        {
            Peer = peer,
            Media = media,
            Message = message,
            RandomId = randomId,
            Silent = silent,
            Background = background,
            ClearDraft = clearDraft,
            Noforwards = noforwards,
            UpdateStickersetsOrder = updateStickersetsOrder,
            InvertMedia = invertMedia,
            AllowPaidFloodskip = allowPaidFloodskip,
            Transcribed = transcribed,
            ReplyTo = replyTo,
            TranscriptionTimestamps = transcriptionTimestamps,
            ReplyMarkup = replyMarkup,
            Entities = entities,
            ScheduleDate = scheduleDate,
            ScheduleRepeatPeriod = scheduleRepeatPeriod,
            SendAs = sendAs,
            QuickReplyShortcut = quickReplyShortcut,
            Effect = effect,
            AllowPaidStars = allowPaidStars,
            SuggestedPost = suggestedPost,
        };
        return _client.CallAsync(req, ct);
    }
}
