using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<bool> CheckUsernameAsync(IInputChannel channel, string username, CancellationToken ct = default)
    {
        var req = new ChannelsCheckUsernameFunc
        {
            Channel = channel,
            Username = username,
        };
        return _client.CallAsync(req, ct);
    }
}
