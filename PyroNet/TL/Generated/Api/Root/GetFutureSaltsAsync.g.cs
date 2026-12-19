using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PyroNetApi
{
    public Task<IFutureSalts> GetFutureSaltsAsync(int num, CancellationToken ct = default)
    {
        var req = new GetFutureSaltsFunc
        {
            Num = num,
        };
        return _client.CallAsync(req, ct);
    }
}
