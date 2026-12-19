using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<bool> ToggleUsernameAsync(IInputChannel channel, string username, bool active, CancellationToken ct = default)
    {
        var req = new ChannelsToggleUsernameFunc
        {
            Channel = channel,
            Username = username,
            Active = active,
        };
        return _client.CallAsync(req, ct);
    }
}
