using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> EditInlineBotMessageAsync(IInputBotInlineMessageID id, bool noWebpage = false, bool invertMedia = false, bool transcribed = false, string? message = null, List<ITranscriptionTimestamp>? transcriptionTimestamps = null, IInputMedia? media = null, IReplyMarkup? replyMarkup = null, List<IMessageEntity>? entities = null, IInputRichMessage? richMessage = null, CancellationToken ct = default)
    {
        var req = new MessagesEditInlineBotMessageFunc
        {
            Id = id,
            NoWebpage = noWebpage,
            InvertMedia = invertMedia,
            Transcribed = transcribed,
            Message = message,
            TranscriptionTimestamps = transcriptionTimestamps,
            Media = media,
            ReplyMarkup = replyMarkup,
            Entities = entities,
            RichMessage = richMessage,
        };
        return _client.CallAsync(req, ct);
    }
}
