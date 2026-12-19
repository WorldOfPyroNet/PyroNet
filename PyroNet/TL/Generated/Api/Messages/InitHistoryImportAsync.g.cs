using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesHistoryImport> InitHistoryImportAsync(IInputPeer peer, IInputFile file, int mediaCount, CancellationToken ct = default)
    {
        var req = new MessagesInitHistoryImportFunc
        {
            Peer = peer,
            File = file,
            MediaCount = mediaCount,
        };
        return _client.CallAsync(req, ct);
    }
}
