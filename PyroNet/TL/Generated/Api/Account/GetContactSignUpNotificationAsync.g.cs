using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> GetContactSignUpNotificationAsync(CancellationToken ct = default)
    {
        var req = new AccountGetContactSignUpNotificationFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
