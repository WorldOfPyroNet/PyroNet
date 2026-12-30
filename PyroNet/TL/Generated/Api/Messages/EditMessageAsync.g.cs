using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> EditMessageAsync(IInputPeer peer, int id, bool noWebpage = false, bool invertMedia = false, bool transcribed = false, string? message = null, List<ITranscriptionTimestamp>? transcriptionTimestamps = null, IInputMedia? media = null, IReplyMarkup? replyMarkup = null, List<IMessageEntity>? entities = null, int? scheduleDate = null, int? scheduleRepeatPeriod = null, int? quickReplyShortcutId = null, IInputRichMessage? richMessage = null, CancellationToken ct = default)
    {
        var req = new MessagesEditMessageFunc
        {
            Peer = peer,
            Id = id,
            NoWebpage = noWebpage,
            InvertMedia = invertMedia,
            Transcribed = transcribed,
            Message = message,
            TranscriptionTimestamps = transcriptionTimestamps,
            Media = media,
            ReplyMarkup = replyMarkup,
            Entities = entities,
            ScheduleDate = scheduleDate,
            ScheduleRepeatPeriod = scheduleRepeatPeriod,
            QuickReplyShortcutId = quickReplyShortcutId,
            RichMessage = richMessage,
        };
        return _client.CallAsync(req, ct);
    }
}
