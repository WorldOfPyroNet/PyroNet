using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IUpdates> ConfirmSimBindAsync(string phoneCodeHash, string phoneCode, IInputSimInfo? sim = null, CancellationToken ct = default)
    {
        var req = new AccountConfirmSimBindFunc
        {
            PhoneCodeHash = phoneCodeHash,
            PhoneCode = phoneCode,
            Sim = sim,
        };
        return _client.CallAsync(req, ct);
    }
}
