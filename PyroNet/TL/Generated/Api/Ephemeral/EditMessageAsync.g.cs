using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class EphemeralApi
{
    public Task<IUpdates> EditMessageAsync(IInputUser receiverId, int id, bool invertMedia = false, bool welcome = false, bool transcribed = false, IInputPeer? peer = null, string? message = null, List<ITranscriptionTimestamp>? transcriptionTimestamps = null, IInputMedia? media = null, List<IMessageEntity>? entities = null, IReplyMarkup? replyMarkup = null, IInputRichMessage? richMessage = null, CancellationToken ct = default)
    {
        var req = new EphemeralEditMessageFunc
        {
            ReceiverId = receiverId,
            Id = id,
            InvertMedia = invertMedia,
            Welcome = welcome,
            Transcribed = transcribed,
            Peer = peer,
            Message = message,
            TranscriptionTimestamps = transcriptionTimestamps,
            Media = media,
            Entities = entities,
            ReplyMarkup = replyMarkup,
            RichMessage = richMessage,
        };
        return _client.CallAsync(req, ct);
    }
}
