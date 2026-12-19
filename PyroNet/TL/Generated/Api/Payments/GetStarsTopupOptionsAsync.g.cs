using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<List<IStarsTopupOption>> GetStarsTopupOptionsAsync(CancellationToken ct = default)
    {
        var req = new PaymentsGetStarsTopupOptionsFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
