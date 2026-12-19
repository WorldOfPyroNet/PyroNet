using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> DeleteAccountAsync(string reason, IInputCheckPasswordSRP? password = null, CancellationToken ct = default)
    {
        var req = new AccountDeleteAccountFunc
        {
            Reason = reason,
            Password = password,
        };
        return _client.CallAsync(req, ct);
    }
}
