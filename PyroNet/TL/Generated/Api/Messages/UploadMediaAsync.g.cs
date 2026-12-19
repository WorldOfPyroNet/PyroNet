using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessageMedia> UploadMediaAsync(IInputPeer peer, IInputMedia media, string? businessConnectionId = null, CancellationToken ct = default)
    {
        var req = new MessagesUploadMediaFunc
        {
            Peer = peer,
            Media = media,
            BusinessConnectionId = businessConnectionId,
        };
        return _client.CallAsync(req, ct);
    }
}
