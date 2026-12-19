using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> UpdateBusinessGreetingMessageAsync(IInputBusinessGreetingMessage? message = null, CancellationToken ct = default)
    {
        var req = new AccountUpdateBusinessGreetingMessageFunc
        {
            Message = message,
        };
        return _client.CallAsync(req, ct);
    }
}
