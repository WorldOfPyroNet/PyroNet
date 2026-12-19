using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IUpdates> EditBannedAsync(IInputChannel channel, IInputPeer participant, IChatBannedRights bannedRights, CancellationToken ct = default)
    {
        var req = new ChannelsEditBannedFunc
        {
            Channel = channel,
            Participant = participant,
            BannedRights = bannedRights,
        };
        return _client.CallAsync(req, ct);
    }
}
