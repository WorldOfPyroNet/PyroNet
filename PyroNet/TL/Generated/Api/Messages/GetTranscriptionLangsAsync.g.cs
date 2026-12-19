using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<List<string>> GetTranscriptionLangsAsync(IInputPeer? peer = null, CancellationToken ct = default)
    {
        var req = new MessagesGetTranscriptionLangsFunc
        {
            Peer = peer,
        };
        return _client.CallAsync(req, ct);
    }
}
