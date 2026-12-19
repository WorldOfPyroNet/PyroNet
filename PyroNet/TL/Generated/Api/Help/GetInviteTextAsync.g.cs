using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class HelpApi
{
    public Task<IHelpInviteText> GetInviteTextAsync(CancellationToken ct = default)
    {
        var req = new HelpGetInviteTextFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
