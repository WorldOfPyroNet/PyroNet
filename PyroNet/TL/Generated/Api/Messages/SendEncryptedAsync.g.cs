using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesSentEncryptedMessage> SendEncryptedAsync(IInputEncryptedChat peer, long randomId, byte[] data, bool silent = false, CancellationToken ct = default)
    {
        var req = new MessagesSendEncryptedFunc
        {
            Peer = peer,
            RandomId = randomId,
            Data = data,
            Silent = silent,
        };
        return _client.CallAsync(req, ct);
    }
}
