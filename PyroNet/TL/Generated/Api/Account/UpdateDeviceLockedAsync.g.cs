using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> UpdateDeviceLockedAsync(int period, CancellationToken ct = default)
    {
        var req = new AccountUpdateDeviceLockedFunc
        {
            Period = period,
        };
        return _client.CallAsync(req, ct);
    }
}
