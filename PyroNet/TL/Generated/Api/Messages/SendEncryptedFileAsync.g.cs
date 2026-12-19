using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesSentEncryptedMessage> SendEncryptedFileAsync(IInputEncryptedChat peer, long randomId, byte[] data, IInputEncryptedFile file, bool silent = false, CancellationToken ct = default)
    {
        var req = new MessagesSendEncryptedFileFunc
        {
            Peer = peer,
            RandomId = randomId,
            Data = data,
            File = file,
            Silent = silent,
        };
        return _client.CallAsync(req, ct);
    }
}
