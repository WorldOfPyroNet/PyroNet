using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StoriesApi
{
    public Task<IExportedStoryLink> ExportStoryLinkAsync(IInputPeer peer, int id, CancellationToken ct = default)
    {
        var req = new StoriesExportStoryLinkFunc
        {
            Peer = peer,
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
