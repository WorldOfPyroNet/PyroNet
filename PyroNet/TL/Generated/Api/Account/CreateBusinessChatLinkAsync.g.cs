using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IBusinessChatLink> CreateBusinessChatLinkAsync(IInputBusinessChatLink link, CancellationToken ct = default)
    {
        var req = new AccountCreateBusinessChatLinkFunc
        {
            Link = link,
        };
        return _client.CallAsync(req, ct);
    }
}
