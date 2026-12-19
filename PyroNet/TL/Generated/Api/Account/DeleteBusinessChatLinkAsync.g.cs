using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> DeleteBusinessChatLinkAsync(string slug, CancellationToken ct = default)
    {
        var req = new AccountDeleteBusinessChatLinkFunc
        {
            Slug = slug,
        };
        return _client.CallAsync(req, ct);
    }
}
