using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IEncryptedChat> AcceptEncryptionAsync(IInputEncryptedChat peer, byte[] gB, long keyFingerprint, CancellationToken ct = default)
    {
        var req = new MessagesAcceptEncryptionFunc
        {
            Peer = peer,
            GB = gB,
            KeyFingerprint = keyFingerprint,
        };
        return _client.CallAsync(req, ct);
    }
}
