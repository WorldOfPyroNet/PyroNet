using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesTranscribedAudio> TranscribeAudioFileAsync(IInputFile file, CancellationToken ct = default)
    {
        var req = new MessagesTranscribeAudioFileFunc
        {
            File = file,
        };
        return _client.CallAsync(req, ct);
    }
}
