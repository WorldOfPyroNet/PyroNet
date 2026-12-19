using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountResolvedBusinessChatLinks> ResolveBusinessChatLinkAsync(string slug, CancellationToken ct = default)
    {
        var req = new AccountResolveBusinessChatLinkFunc
        {
            Slug = slug,
        };
        return _client.CallAsync(req, ct);
    }
}
