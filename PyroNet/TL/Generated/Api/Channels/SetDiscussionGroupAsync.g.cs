using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<bool> SetDiscussionGroupAsync(IInputChannel broadcast, IInputChannel group, CancellationToken ct = default)
    {
        var req = new ChannelsSetDiscussionGroupFunc
        {
            Broadcast = broadcast,
            Group = group,
        };
        return _client.CallAsync(req, ct);
    }
}
