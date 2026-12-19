using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> UpdateStatusAsync(bool offline, CancellationToken ct = default)
    {
        var req = new AccountUpdateStatusFunc
        {
            Offline = offline,
        };
        return _client.CallAsync(req, ct);
    }
}
