using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IUpdates> CreateChannelAsync(string title, string about, bool broadcast = false, bool megagroup = false, bool forImport = false, bool forum = false, IInputGeoPoint? geoPoint = null, string? address = null, int? ttlPeriod = null, CancellationToken ct = default)
    {
        var req = new ChannelsCreateChannelFunc
        {
            Title = title,
            About = about,
            Broadcast = broadcast,
            Megagroup = megagroup,
            ForImport = forImport,
            Forum = forum,
            GeoPoint = geoPoint,
            Address = address,
            TtlPeriod = ttlPeriod,
        };
        return _client.CallAsync(req, ct);
    }
}
