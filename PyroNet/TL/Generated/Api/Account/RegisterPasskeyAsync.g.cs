using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IPasskey> RegisterPasskeyAsync(IInputPasskeyCredential credential, CancellationToken ct = default)
    {
        var req = new AccountRegisterPasskeyFunc
        {
            Credential = credential,
        };
        return _client.CallAsync(req, ct);
    }
}
