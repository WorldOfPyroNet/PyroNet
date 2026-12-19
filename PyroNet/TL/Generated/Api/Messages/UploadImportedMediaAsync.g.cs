using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessageMedia> UploadImportedMediaAsync(IInputPeer peer, long importId, string fileName, IInputMedia media, CancellationToken ct = default)
    {
        var req = new MessagesUploadImportedMediaFunc
        {
            Peer = peer,
            ImportId = importId,
            FileName = fileName,
            Media = media,
        };
        return _client.CallAsync(req, ct);
    }
}
