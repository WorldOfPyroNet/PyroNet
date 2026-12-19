using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IUpdates> EditTitleAsync(IInputChannel channel, string title, CancellationToken ct = default)
    {
        var req = new ChannelsEditTitleFunc
        {
            Channel = channel,
            Title = title,
        };
        return _client.CallAsync(req, ct);
    }
}
