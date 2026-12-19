using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IEncryptedFile> UploadEncryptedFileAsync(IInputEncryptedChat peer, IInputEncryptedFile file, CancellationToken ct = default)
    {
        var req = new MessagesUploadEncryptedFileFunc
        {
            Peer = peer,
            File = file,
        };
        return _client.CallAsync(req, ct);
    }
}
