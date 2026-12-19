using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesSentEncryptedMessage> SendEncryptedServiceAsync(IInputEncryptedChat peer, long randomId, byte[] data, CancellationToken ct = default)
    {
        var req = new MessagesSendEncryptedServiceFunc
        {
            Peer = peer,
            RandomId = randomId,
            Data = data,
        };
        return _client.CallAsync(req, ct);
    }
}
