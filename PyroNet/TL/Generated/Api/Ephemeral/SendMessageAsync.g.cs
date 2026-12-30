using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class EphemeralApi
{
    public Task<IUpdates> SendMessageAsync(IInputUser receiverId, string message, long randomId, bool invertMedia = false, bool welcome = false, bool anchor = false, bool noforwards = false, bool transcribed = false, IInputPeer? peer = null, long? queryId = null, List<ITranscriptionTimestamp>? transcriptionTimestamps = null, List<IMessageEntity>? entities = null, IInputMedia? media = null, IReplyMarkup? replyMarkup = null, IInputRichMessage? richMessage = null, IInputReplyTo? replyTo = null, CancellationToken ct = default)
    {
        var req = new EphemeralSendMessageFunc
        {
            ReceiverId = receiverId,
            Message = message,
            RandomId = randomId,
            InvertMedia = invertMedia,
            Welcome = welcome,
            Anchor = anchor,
            Noforwards = noforwards,
            Transcribed = transcribed,
            Peer = peer,
            QueryId = queryId,
            TranscriptionTimestamps = transcriptionTimestamps,
            Entities = entities,
            Media = media,
            ReplyMarkup = replyMarkup,
            RichMessage = richMessage,
            ReplyTo = replyTo,
        };
        return _client.CallAsync(req, ct);
    }
}
