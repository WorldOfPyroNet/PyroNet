using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountPasswordSettings> GetPasswordSettingsAsync(IInputCheckPasswordSRP password, CancellationToken ct = default)
    {
        var req = new AccountGetPasswordSettingsFunc
        {
            Password = password,
        };
        return _client.CallAsync(req, ct);
    }
}
