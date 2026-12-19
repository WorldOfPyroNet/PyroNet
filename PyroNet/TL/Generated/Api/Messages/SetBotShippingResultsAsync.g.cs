using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> SetBotShippingResultsAsync(long queryId, string? error = null, List<IShippingOption>? shippingOptions = null, CancellationToken ct = default)
    {
        var req = new MessagesSetBotShippingResultsFunc
        {
            QueryId = queryId,
            Error = error,
            ShippingOptions = shippingOptions,
        };
        return _client.CallAsync(req, ct);
    }
}
