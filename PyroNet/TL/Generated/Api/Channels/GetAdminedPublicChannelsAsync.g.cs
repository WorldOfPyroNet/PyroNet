using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IMessagesChats> GetAdminedPublicChannelsAsync(bool byLocation = false, bool checkLimit = false, bool forPersonal = false, bool forCommunityPeer = false, CancellationToken ct = default)
    {
        var req = new ChannelsGetAdminedPublicChannelsFunc
        {
            ByLocation = byLocation,
            CheckLimit = checkLimit,
            ForPersonal = forPersonal,
            ForCommunityPeer = forCommunityPeer,
        };
        return _client.CallAsync(req, ct);
    }
}
