using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IUpdates> ConfirmSimBindNativeAsync(string nonce, IInputSimStatus status, CancellationToken ct = default)
    {
        var req = new AccountConfirmSimBindNativeFunc
        {
            Nonce = nonce,
            Status = status,
        };
        return _client.CallAsync(req, ct);
    }
}
