using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<bool> UpdateUsernameAsync(IInputChannel channel, string username, CancellationToken ct = default)
    {
        var req = new ChannelsUpdateUsernameFunc
        {
            Channel = channel,
            Username = username,
        };
        return _client.CallAsync(req, ct);
    }
}
