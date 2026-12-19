using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class FoldersApi
{
    public Task<IUpdates> EditPeerFoldersAsync(List<IInputFolderPeer> folderPeers, CancellationToken ct = default)
    {
        var req = new FoldersEditPeerFoldersFunc
        {
            FolderPeers = folderPeers,
        };
        return _client.CallAsync(req, ct);
    }
}
