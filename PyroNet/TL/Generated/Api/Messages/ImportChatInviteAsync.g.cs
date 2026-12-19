using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesChatInviteJoinResult> ImportChatInviteAsync(string hash, CancellationToken ct = default)
    {
        var req = new MessagesImportChatInviteFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
