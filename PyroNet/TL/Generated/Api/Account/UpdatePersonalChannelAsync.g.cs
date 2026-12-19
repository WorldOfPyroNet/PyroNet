using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> UpdatePersonalChannelAsync(IInputChannel channel, CancellationToken ct = default)
    {
        var req = new AccountUpdatePersonalChannelFunc
        {
            Channel = channel,
        };
        return _client.CallAsync(req, ct);
    }
}
