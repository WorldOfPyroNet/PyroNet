using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class HelpApi
{
    public Task<bool> AcceptTermsOfServiceAsync(IDataJSON id, CancellationToken ct = default)
    {
        var req = new HelpAcceptTermsOfServiceFunc
        {
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
