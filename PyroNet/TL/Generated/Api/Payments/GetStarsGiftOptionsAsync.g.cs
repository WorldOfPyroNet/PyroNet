using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<List<IStarsGiftOption>> GetStarsGiftOptionsAsync(IInputUser? userId = null, CancellationToken ct = default)
    {
        var req = new PaymentsGetStarsGiftOptionsFunc
        {
            UserId = userId,
        };
        return _client.CallAsync(req, ct);
    }
}
