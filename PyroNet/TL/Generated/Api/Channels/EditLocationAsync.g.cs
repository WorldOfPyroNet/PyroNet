using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<bool> EditLocationAsync(IInputChannel channel, IInputGeoPoint geoPoint, string address, CancellationToken ct = default)
    {
        var req = new ChannelsEditLocationFunc
        {
            Channel = channel,
            GeoPoint = geoPoint,
            Address = address,
        };
        return _client.CallAsync(req, ct);
    }
}
