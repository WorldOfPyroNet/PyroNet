using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> UpdatePasswordSettingsAsync(IInputCheckPasswordSRP password, IAccountPasswordInputSettings newSettings, CancellationToken ct = default)
    {
        var req = new AccountUpdatePasswordSettingsFunc
        {
            Password = password,
            NewSettings = newSettings,
        };
        return _client.CallAsync(req, ct);
    }
}
