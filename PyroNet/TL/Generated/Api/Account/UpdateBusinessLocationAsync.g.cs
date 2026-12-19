using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> UpdateBusinessLocationAsync(IInputGeoPoint? geoPoint = null, string? address = null, CancellationToken ct = default)
    {
        var req = new AccountUpdateBusinessLocationFunc
        {
            GeoPoint = geoPoint,
            Address = address,
        };
        return _client.CallAsync(req, ct);
    }
}
