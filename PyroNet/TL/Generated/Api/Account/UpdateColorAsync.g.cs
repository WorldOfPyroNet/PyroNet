using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> UpdateColorAsync(bool forProfile = false, IPeerColor? color = null, CancellationToken ct = default)
    {
        var req = new AccountUpdateColorFunc
        {
            ForProfile = forProfile,
            Color = color,
        };
        return _client.CallAsync(req, ct);
    }
}
