using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> SetContactSignUpNotificationAsync(bool silent, CancellationToken ct = default)
    {
        var req = new AccountSetContactSignUpNotificationFunc
        {
            Silent = silent,
        };
        return _client.CallAsync(req, ct);
    }
}
