using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class HelpApi
{
    public Task<IHelpUserInfo> GetUserInfoAsync(IInputUser userId, CancellationToken ct = default)
    {
        var req = new HelpGetUserInfoFunc
        {
            UserId = userId,
        };
        return _client.CallAsync(req, ct);
    }
}
