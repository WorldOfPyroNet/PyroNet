using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesTranscribedAudio> TranscribeAudioAsync(IInputPeer peer, int msgId, CancellationToken ct = default)
    {
        var req = new MessagesTranscribeAudioFunc
        {
            Peer = peer,
            MsgId = msgId,
        };
        return _client.CallAsync(req, ct);
    }
}
