using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> UpdateBusinessAwayMessageAsync(IInputBusinessAwayMessage? message = null, CancellationToken ct = default)
    {
        var req = new AccountUpdateBusinessAwayMessageFunc
        {
            Message = message,
        };
        return _client.CallAsync(req, ct);
    }
}
