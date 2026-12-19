using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class HelpApi
{
    public Task<IHelpDeepLinkInfo> GetDeepLinkInfoAsync(string path, CancellationToken ct = default)
    {
        var req = new HelpGetDeepLinkInfoFunc
        {
            Path = path,
        };
        return _client.CallAsync(req, ct);
    }
}
