using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> ReportEncryptedSpamAsync(IInputEncryptedChat peer, CancellationToken ct = default)
    {
        var req = new MessagesReportEncryptedSpamFunc
        {
            Peer = peer,
        };
        return _client.CallAsync(req, ct);
    }
}
