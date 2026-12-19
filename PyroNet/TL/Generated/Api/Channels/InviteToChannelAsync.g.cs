using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IMessagesInvitedUsers> InviteToChannelAsync(IInputChannel channel, List<IInputUser> users, CancellationToken ct = default)
    {
        var req = new ChannelsInviteToChannelFunc
        {
            Channel = channel,
            Users = users,
        };
        return _client.CallAsync(req, ct);
    }
}
