using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IUpdates> ToggleJoinRequestAsync(IInputChannel channel, bool enabled, bool applyToInvites = false, IInputUser? guardBot = null, CancellationToken ct = default)
    {
        var req = new ChannelsToggleJoinRequestFunc
        {
            Channel = channel,
            Enabled = enabled,
            ApplyToInvites = applyToInvites,
            GuardBot = guardBot,
        };
        return _client.CallAsync(req, ct);
    }
}
