using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> ReadEncryptedHistoryAsync(IInputEncryptedChat peer, int maxDate, CancellationToken ct = default)
    {
        var req = new MessagesReadEncryptedHistoryFunc
        {
            Peer = peer,
            MaxDate = maxDate,
        };
        return _client.CallAsync(req, ct);
    }
}
