using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class UpdatesApi
{
    public Task<IUpdatesDifference> GetDifferenceAsync(int pts, int date, int qts, int? ptsLimit = null, int? ptsTotalLimit = null, int? qtsLimit = null, CancellationToken ct = default)
    {
        var req = new UpdatesGetDifferenceFunc
        {
            Pts = pts,
            Date = date,
            Qts = qts,
            PtsLimit = ptsLimit,
            PtsTotalLimit = ptsTotalLimit,
            QtsLimit = qtsLimit,
        };
        return _client.CallAsync(req, ct);
    }
}
