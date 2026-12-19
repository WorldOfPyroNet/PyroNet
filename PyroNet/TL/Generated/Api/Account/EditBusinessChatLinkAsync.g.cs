using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IBusinessChatLink> EditBusinessChatLinkAsync(string slug, IInputBusinessChatLink link, CancellationToken ct = default)
    {
        var req = new AccountEditBusinessChatLinkFunc
        {
            Slug = slug,
            Link = link,
        };
        return _client.CallAsync(req, ct);
    }
}
