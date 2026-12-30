using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountSimBindNonce> RequestSimBindNativeAsync(CancellationToken ct = default)
    {
        var req = new AccountRequestSimBindNativeFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
