using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> StartHistoryImportAsync(IInputPeer peer, long importId, CancellationToken ct = default)
    {
        var req = new MessagesStartHistoryImportFunc
        {
            Peer = peer,
            ImportId = importId,
        };
        return _client.CallAsync(req, ct);
    }
}
