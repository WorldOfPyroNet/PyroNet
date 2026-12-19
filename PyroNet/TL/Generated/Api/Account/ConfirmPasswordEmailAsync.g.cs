using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> ConfirmPasswordEmailAsync(string code, CancellationToken ct = default)
    {
        var req = new AccountConfirmPasswordEmailFunc
        {
            Code = code,
        };
        return _client.CallAsync(req, ct);
    }
}
