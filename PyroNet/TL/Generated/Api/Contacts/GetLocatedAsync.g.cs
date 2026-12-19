using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ContactsApi
{
    public Task<IUpdates> GetLocatedAsync(IInputGeoPoint geoPoint, bool background = false, int? selfExpires = null, CancellationToken ct = default)
    {
        var req = new ContactsGetLocatedFunc
        {
            GeoPoint = geoPoint,
            Background = background,
            SelfExpires = selfExpires,
        };
        return _client.CallAsync(req, ct);
    }
}
