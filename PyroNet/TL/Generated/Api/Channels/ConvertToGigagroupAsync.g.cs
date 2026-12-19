using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IUpdates> ConvertToGigagroupAsync(IInputChannel channel, CancellationToken ct = default)
    {
        var req = new ChannelsConvertToGigagroupFunc
        {
            Channel = channel,
        };
        return _client.CallAsync(req, ct);
    }
}
