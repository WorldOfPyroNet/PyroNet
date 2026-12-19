using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IMessagesChats> GetGroupsForDiscussionAsync(CancellationToken ct = default)
    {
        var req = new ChannelsGetGroupsForDiscussionFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
