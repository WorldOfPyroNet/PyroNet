using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> RateTranscribedAudioAsync(IInputPeer peer, int msgId, long transcriptionId, bool good, CancellationToken ct = default)
    {
        var req = new MessagesRateTranscribedAudioFunc
        {
            Peer = peer,
            MsgId = msgId,
            TranscriptionId = transcriptionId,
            Good = good,
        };
        return _client.CallAsync(req, ct);
    }
}
