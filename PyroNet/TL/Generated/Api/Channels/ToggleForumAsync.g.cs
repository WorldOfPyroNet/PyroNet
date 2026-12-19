using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IUpdates> ToggleForumAsync(IInputChannel channel, bool enabled, bool tabs, bool sidebar, CancellationToken ct = default)
    {
        var req = new ChannelsToggleForumFunc
        {
            Channel = channel,
            Enabled = enabled,
            Tabs = tabs,
            Sidebar = sidebar,
        };
        return _client.CallAsync(req, ct);
    }
}
