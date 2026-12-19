using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> InvalidateSignInCodesAsync(List<string> codes, CancellationToken ct = default)
    {
        var req = new AccountInvalidateSignInCodesFunc
        {
            Codes = codes,
        };
        return _client.CallAsync(req, ct);
    }
}
