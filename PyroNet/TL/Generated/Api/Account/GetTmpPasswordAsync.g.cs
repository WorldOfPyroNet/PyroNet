using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountTmpPassword> GetTmpPasswordAsync(IInputCheckPasswordSRP password, int period, CancellationToken ct = default)
    {
        var req = new AccountGetTmpPasswordFunc
        {
            Password = password,
            Period = period,
        };
        return _client.CallAsync(req, ct);
    }
}
